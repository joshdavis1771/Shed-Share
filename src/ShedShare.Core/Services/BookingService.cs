using ShedShare.Core.Availability;
using ShedShare.Core.Entities;
using ShedShare.Core.Exceptions;
using ShedShare.Core.Photos;
using ShedShare.Core.Repositories;
using ShedShare.Core.Time;
using ShedShare.Core.Waitlist;

namespace ShedShare.Core.Services;

public class BookingService(
  IItemRepository items,
  IBookingRepository bookings,
  IMembershipRepository memberships,
  IHandoverRepository handovers,
  IWaitlistRepository waitlist,
  WaitlistService waitlistService,
  IUnitOfWork unitOfWork,
  TimeProvider clock)
{
  public Task<Booking> RequestAsync(int itemId, string borrowerId, DateOnly start, DateOnly end) =>
    unitOfWork.InSerializableTransactionAsync(async () =>
    {
      var (item, taken, blocked) = await LoadAvailabilityAsync(itemId);

      AvailabilityChecker
        .Check(item, borrowerId, start, end, clock.Today(), taken, blocked)
        .ThrowIfRefused();

      return await CreateBookingAsync(item, borrowerId, start, end);
    });

  // The person with a live offer takes it up
  public Task<Booking> ClaimOfferAsync(int itemId, string userId) =>
    unitOfWork.InSerializableTransactionAsync(async () =>
    {
      var entry = await waitlist.GetAsync(itemId, userId)
        ?? throw ShedShareException.NotFound("You're not on the waiting list for this item.");

      if (!entry.OfferIsActive(clock.GetUtcNow()))
      {
        throw ShedShareException.Conflict("You don't have an offer for this item right now, or it has expired.");
      }

      var (item, taken, blocked) = await LoadAvailabilityAsync(itemId, exceptEntryId: entry.Id);
      AvailabilityChecker
        .Check(item, userId, entry.StartDate, entry.EndDate, clock.Today(), taken, blocked)
        .ThrowIfRefused();

      await waitlist.RemoveAsync(entry);
      return await CreateBookingAsync(item, userId, entry.StartDate, entry.EndDate);
    });

  public async Task<Booking> ApproveAsync(int bookingId, string userId)
  {
    var (booking, item) = await GetBookingAndItemAsync(bookingId);
    EnsureOwner(item, userId, "Only the item's owner can approve a booking.");

    booking.Approve();
    await bookings.UpdateAsync(booking);
    return booking;
  }

  public async Task<Booking> DeclineAsync(int bookingId, string userId)
  {
    var (booking, item) = await GetBookingAndItemAsync(bookingId);
    EnsureOwner(item, userId, "Only the item's owner can decline a booking.");

    booking.Decline();
    await bookings.UpdateAsync(booking);
    await waitlistService.OfferFreedSlotsAsync(item.Id);
    return booking;
  }

  public async Task<Booking> CancelAsync(int bookingId, string userId)
  {
    var (booking, item) = await GetBookingAndItemAsync(bookingId);
    if (booking.BorrowerId != userId && item.OwnerId != userId)
    {
      throw ShedShareException.Forbidden("Only the borrower or the owner can cancel a booking.");
    }

    booking.Cancel();
    await bookings.UpdateAsync(booking);
    await waitlistService.OfferFreedSlotsAsync(item.Id);
    return booking;
  }

  public Task<Booking> ExtendAsync(int bookingId, string userId, DateOnly newEnd) =>
    unitOfWork.InSerializableTransactionAsync(async () =>
    {
      var (booking, _) = await GetBookingAndItemAsync(bookingId);
      if (booking.BorrowerId != userId)
      {
        throw ShedShareException.Forbidden("Only the borrower can ask for more days.");
      }

      // Leave this booking out, or it would clash with itself
      var (item, taken, blocked) = await LoadAvailabilityAsync(booking.ItemId, exceptBookingId: booking.Id);
      AvailabilityChecker.CheckExtension(item, booking, newEnd, taken, blocked).ThrowIfRefused();

      booking.Extend(newEnd);
      await bookings.UpdateAsync(booking);
      return booking;
    });

  public Task<Handover> ConfirmHandoverAsync(
    int bookingId, string userId, HandoverKind kind, string? note, string? photoBlobPath = null) =>
    unitOfWork.InSerializableTransactionAsync(async () =>
    {
      var (booking, item) = await GetBookingAndItemAsync(bookingId);
      var isOwner = item.OwnerId == userId;
      var isBorrower = booking.BorrowerId == userId;
      if (!isOwner && !isBorrower)
      {
        throw ShedShareException.Forbidden("Only the owner and the borrower can confirm a hand-over.");
      }

      if (kind == HandoverKind.PickUp)
      {
        if (booking.Status != BookingStatus.Approved)
        {
          throw ShedShareException.Conflict("Only an approved booking can be picked up.");
        }
        if (clock.Today() < booking.StartDate)
        {
          throw ShedShareException.Conflict($"It can't be picked up before {booking.StartDate:d MMM}.");
        }
      }
      else if (booking.Status is not (BookingStatus.PickedUp or BookingStatus.Overdue))
      {
        throw ShedShareException.Conflict("Only an item that's been picked up can be returned.");
      }

      var existing = await handovers.GetAsync(bookingId, kind);
      var handover = existing ?? new Handover { BookingId = bookingId, Kind = kind };

      if (isOwner) handover.OwnerConfirmed = true;
      if (isBorrower) handover.BorrowerConfirmed = true;
      handover.AddNote(note);
      if (photoBlobPath is not null)
      {
        if (!PhotoPaths.BelongsToBooking(photoBlobPath, bookingId))
        {
          throw ShedShareException.BadRequest("That photo wasn't uploaded for this booking.");
        }
        handover.PhotoBlobPath = photoBlobPath;
      }

      if (handover.IsComplete)
      {
        if (kind == HandoverKind.PickUp) booking.MarkPickedUp();
        else booking.MarkReturned(clock.GetUtcNow());
      }

      if (existing is null) await handovers.AddAsync(handover);
      else await handovers.UpdateAsync(handover);

      await bookings.UpdateAsync(booking);
      return handover;
    });

  public async Task<IReadOnlyList<DayAvailability>> GetCalendarAsync(int itemId, DateOnly? from, DateOnly? to)
  {
    var start = from ?? clock.Today();
    var end = to ?? start.AddDays(59);
    if (end < start || end.DayNumber - start.DayNumber > 366)
    {
      throw ShedShareException.BadRequest("Ask for up to a year of days, with 'to' on or after 'from'.");
    }

    var (_, taken, blocked) = await LoadAvailabilityAsync(itemId);
    return AvailabilityChecker.GetCalendar(start, end, taken, blocked);
  }

  // Items with no bookings, live offers or blocked days between 'from' and 'to'.
  // A few queries per item: fine for a street's worth of tools (see the Redis stretch goal).
  public async Task<IReadOnlyList<Item>> WhichAreFreeAsync(IReadOnlyList<Item> candidates, DateOnly from, DateOnly to)
  {
    if (to <= from)
    {
      throw ShedShareException.BadRequest("'freeTo' must be after 'freeFrom'.");
    }

    var wanted = new DateRange(from, to);
    var free = new List<Item>();

    foreach (var item in candidates)
    {
      var (_, taken, blocked) = await LoadAvailabilityAsync(item.Id);
      if (!taken.Any(wanted.Overlaps) && !blocked.Any(wanted.Contains))
      {
        free.Add(item);
      }
    }

    return free;
  }

  public async Task BlockDayAsync(int itemId, string userId, DateOnly day)
  {
    var item = await GetItemAsync(itemId);
    EnsureOwner(item, userId, "Only the item's owner can block out days.");

    await items.AddBlockedDayAsync(new BlockedDay { ItemId = itemId, Day = day });
  }

  public async Task UnblockDayAsync(int itemId, string userId, DateOnly day)
  {
    var item = await GetItemAsync(itemId);
    EnsureOwner(item, userId, "Only the item's owner can unblock days.");

    await items.RemoveBlockedDayAsync(itemId, day);
  }

  // Everything that stops a booking: other bookings, live offers and blocked days
  private async Task<(Item Item, List<DateRange> Taken, IReadOnlyList<DateOnly> Blocked)> LoadAvailabilityAsync(
    int itemId, int? exceptBookingId = null, int? exceptEntryId = null)
  {
    var item = await GetItemAsync(itemId);
    var existing = await bookings.GetByItemAsync(itemId);
    var entries = await waitlist.GetForItemAsync(itemId);
    var blocked = await items.GetBlockedDaysAsync(itemId);

    var taken = AvailabilityChecker.TakenRanges(existing, exceptBookingId)
      .Concat(WaitlistRules.OfferedRanges(entries, clock.GetUtcNow(), exceptEntryId))
      .ToList();

    return (item, taken, blocked);
  }

  private async Task<Booking> CreateBookingAsync(Item item, string borrowerId, DateOnly start, DateOnly end)
  {
    var booking = new Booking
    {
      ItemId = item.Id,
      BorrowerId = borrowerId,
      StartDate = start,
      EndDate = end,
    };

    if (item.AutoApprove && await IsTrustedAsync(item.GroupId, borrowerId))
    {
      booking.Approve();
    }

    await bookings.AddAsync(booking);
    return booking;
  }

  private async Task<Item> GetItemAsync(int itemId) =>
    await items.GetByIdAsync(itemId) ?? throw ShedShareException.NotFound("Item not found.");

  private async Task<(Booking Booking, Item Item)> GetBookingAndItemAsync(int bookingId)
  {
    var booking = await bookings.GetByIdAsync(bookingId)
      ?? throw ShedShareException.NotFound("Booking not found.");
    var item = await GetItemAsync(booking.ItemId);
    return (booking, item);
  }

  private async Task<bool> IsTrustedAsync(int groupId, string userId) =>
    (await memberships.GetAsync(groupId, userId))?.TrustedByDefault == true;

  private static void EnsureOwner(Item item, string userId, string message)
  {
    if (item.OwnerId != userId) throw ShedShareException.Forbidden(message);
  }
}
