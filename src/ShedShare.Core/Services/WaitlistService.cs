using ShedShare.Core.Availability;
using ShedShare.Core.Entities;
using ShedShare.Core.Exceptions;
using ShedShare.Core.Notifications;
using ShedShare.Core.Repositories;
using ShedShare.Core.Time;
using ShedShare.Core.Waitlist;

namespace ShedShare.Core.Services;

public class WaitlistService(
  IItemRepository items,
  IBookingRepository bookings,
  IWaitlistRepository waitlist,
  INotifier notifier,
  IUnitOfWork unitOfWork,
  TimeProvider clock)
{
  public Task<WaitlistEntry> JoinAsync(int itemId, string userId, DateOnly start, DateOnly end) =>
    unitOfWork.InSerializableTransactionAsync(async () =>
    {
      var item = await items.GetByIdAsync(itemId) ?? throw ShedShareException.NotFound("Item not found.");

      if (await waitlist.GetAsync(itemId, userId) is not null)
      {
        throw ShedShareException.Conflict(
          "You're already on the waiting list for this item. Leave it first to change your dates.");
      }

      var existing = await bookings.GetByItemAsync(itemId);
      var entries = await waitlist.GetForItemAsync(itemId);
      var blocked = await items.GetBlockedDaysAsync(itemId);
      var taken = AvailabilityChecker.TakenRanges(existing)
        .Concat(WaitlistRules.OfferedRanges(entries, clock.GetUtcNow()));

      // Only join the queue when the days really are taken
      var result = AvailabilityChecker.Check(item, userId, start, end, clock.Today(), taken, blocked);
      if (result.IsAllowed)
      {
        throw ShedShareException.BadRequest("Those days are free, so you can book them straight away.");
      }
      if (result.Problem != AvailabilityProblem.DatesTaken)
      {
        result.ThrowIfRefused(); // e.g. too long, or your own item
      }

      var entry = new WaitlistEntry
      {
        ItemId = itemId,
        UserId = userId,
        StartDate = start,
        EndDate = end,
        Position = entries.Count == 0 ? 1 : entries.Max(e => e.Position) + 1,
      };
      await waitlist.AddAsync(entry);
      return entry;
    });

  public async Task LeaveAsync(int itemId, string userId)
  {
    var entry = await waitlist.GetAsync(itemId, userId)
      ?? throw ShedShareException.NotFound("You're not on the waiting list for this item.");

    var hadOffer = entry.OfferIsActive(clock.GetUtcNow());
    await waitlist.RemoveAsync(entry);

    // Turning down an offer passes it to the next person straight away
    if (hadOffer) await OfferFreedSlotsAsync(itemId);
  }

  // Called whenever days might have become free: a cancel, a decline or an expired offer
  public async Task<int> OfferFreedSlotsAsync(int itemId)
  {
    var item = await items.GetByIdAsync(itemId);
    if (item is null) return 0;

    var entries = await waitlist.GetForItemAsync(itemId);
    if (entries.Count == 0) return 0;

    var now = clock.GetUtcNow();
    var existing = await bookings.GetByItemAsync(itemId);
    var blocked = await items.GetBlockedDaysAsync(itemId);

    var offers = WaitlistRules.PickNewOffers(
      item, entries, AvailabilityChecker.TakenRanges(existing), blocked, clock.Today(), now);
    if (offers.Count == 0) return 0;

    foreach (var entry in offers)
    {
      entry.MakeOffer(now);
    }
    await waitlist.SaveChangesAsync();

    foreach (var entry in offers)
    {
      await notifier.NotifyAsync(entry.UserId,
        $"{item.Name} is free from {entry.StartDate:d MMM} to {entry.EndDate:d MMM}. Claim it within 24 hours.");
    }
    return offers.Count;
  }

  // Run by the hourly sweep. Returns how many entries were removed.
  public async Task<int> ExpireOffersAsync()
  {
    var stale = await waitlist.GetStaleAsync(clock.GetUtcNow(), clock.Today());
    if (stale.Count == 0) return 0;

    await waitlist.RemoveRangeAsync(stale);

    foreach (var itemId in stale.Select(e => e.ItemId).Distinct())
    {
      await OfferFreedSlotsAsync(itemId);
    }

    return stale.Count;
  }
}
