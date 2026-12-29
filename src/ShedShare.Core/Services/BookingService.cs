using ShedShare.Core.Availability;
using ShedShare.Core.Entities;
using ShedShare.Core.Exceptions;
using ShedShare.Core.Repositories;
using ShedShare.Core.Time;

namespace ShedShare.Core.Services;

public class BookingService(
  IItemRepository items,
  IBookingRepository bookings,
  IMembershipRepository memberships,
  IUnitOfWork unitOfWork,
  TimeProvider clock)
{
  public Task<Booking> RequestAsync(int itemId, string borrowerId, DateOnly start, DateOnly end) =>
    unitOfWork.InSerializableTransactionAsync(async () =>
    {
      var item = await GetItemAsync(itemId);
      var existing = await bookings.GetByItemAsync(itemId);
      var blocked = await items.GetBlockedDaysAsync(itemId);

      AvailabilityChecker
        .Check(item, borrowerId, start, end, clock.Today(),
          AvailabilityChecker.TakenRanges(existing), blocked)
        .ThrowIfRefused();

      var booking = new Booking
      {
        ItemId = item.Id,
        BorrowerId = borrowerId,
        StartDate = start,
        EndDate = end,
      };

      // Auto-approve only for people the group marks as trusted
      if (item.AutoApprove && await IsTrustedAsync(item.GroupId, borrowerId))
      {
        booking.Approve();
      }

      await bookings.AddAsync(booking);
      return booking;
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
    return booking;
  }

  public async Task<Booking> CancelAsync(int bookingId, string userId)
  {
    var (booking, item) = await GetBookingAndItemAsync(bookingId);
    if (booking.BorrowerId != userId && item.OwnerId != userId)
    {
      throw ShedShareException.Forbidden("Only the borrower or the owner can cancel a booking.");
    }

    booking.Cancel(); // refused once the item has been picked up
    await bookings.UpdateAsync(booking);
    return booking;
  }

  public async Task<IReadOnlyList<DayAvailability>> GetCalendarAsync(int itemId, DateOnly? from, DateOnly? to)
  {
    await GetItemAsync(itemId);

    var start = from ?? clock.Today();
    var end = to ?? start.AddDays(59);
    if (end < start || end.DayNumber - start.DayNumber > 366)
    {
      throw ShedShareException.BadRequest("Ask for up to a year of days, with 'to' on or after 'from'.");
    }

    var existing = await bookings.GetByItemAsync(itemId);
    var blocked = await items.GetBlockedDaysAsync(itemId);
    return AvailabilityChecker.GetCalendar(start, end, AvailabilityChecker.TakenRanges(existing), blocked);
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
