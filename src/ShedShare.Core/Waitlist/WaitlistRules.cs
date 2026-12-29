using ShedShare.Core.Availability;
using ShedShare.Core.Entities;

namespace ShedShare.Core.Waitlist;

public static class WaitlistRules
{
  // A live offer holds its days, so nobody else can book them while the person decides
  public static IEnumerable<DateRange> OfferedRanges(
    IEnumerable<WaitlistEntry> entries, DateTimeOffset now, int? exceptEntryId = null) =>
    entries
      .Where(e => e.OfferIsActive(now) && e.Id != exceptEntryId)
      .Select(e => e.Dates);

  // Goes down the queue in order and picks everyone whose days are now free
  // and don't clash with an offer already made (including ones picked here).
  public static IReadOnlyList<WaitlistEntry> PickNewOffers(
    Item item,
    IEnumerable<WaitlistEntry> entries,
    IEnumerable<DateRange> bookedRanges,
    IEnumerable<DateOnly> blockedDays,
    DateOnly today,
    DateTimeOffset now)
  {
    var ordered = entries.OrderBy(e => e.Position).ToList();
    var taken = bookedRanges.Concat(OfferedRanges(ordered, now)).ToList();
    var blocked = blockedDays.ToList();
    var picked = new List<WaitlistEntry>();

    foreach (var entry in ordered.Where(e => !e.HasOffer))
    {
      var result = AvailabilityChecker.Check(
        item, entry.UserId, entry.StartDate, entry.EndDate, today, taken, blocked);
      if (!result.IsAllowed) continue;

      picked.Add(entry);
      taken.Add(entry.Dates);
    }

    return picked;
  }
}
