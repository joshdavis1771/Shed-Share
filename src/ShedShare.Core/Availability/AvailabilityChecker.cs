using ShedShare.Core.Entities;

namespace ShedShare.Core.Availability;

public enum DayState
{
  Free,
  Booked,
  Blocked
}

public record DayAvailability(DateOnly Day, DayState State);
// Plain C#: no database, no web code. Everything it needs is passed in.
public static class AvailabilityChecker
{
  // A request holds its days until it's declined or cancelled
  public static bool HoldsDates(BookingStatus status) =>
    status is BookingStatus.Requested
      or BookingStatus.Approved
      or BookingStatus.PickedUp
      or BookingStatus.Overdue;

  public static IEnumerable<DateRange> TakenRanges(IEnumerable<Booking> bookings, int? exceptBookingId = null) =>
    bookings
      .Where(b => HoldsDates(b.Status) && b.Id != exceptBookingId)
      .Select(b => new DateRange(b.StartDate, b.EndDate));

  public static AvailabilityResult Check(
    Item item,
    string borrowerId,
    DateOnly start,
    DateOnly end,
    DateOnly today,
    IEnumerable<DateRange> taken,
    IEnumerable<DateOnly> blockedDays)
  {
    if (end <= start)
    {
      return AvailabilityResult.Refused(AvailabilityProblem.InvalidDates,
        "The return day must be after the pick-up day.");
    }

    if (start < today)
    {
      return AvailabilityResult.Refused(AvailabilityProblem.StartInPast,
        "The pick-up day can't be in the past.");
    }

    if (item.OwnerId == borrowerId)
    {
      return AvailabilityResult.Refused(AvailabilityProblem.OwnItem,
        "You can't book your own item.");
    }

    var wanted = new DateRange(start, end);

    if (wanted.Days > item.MaxDays)
    {
      return AvailabilityResult.Refused(AvailabilityProblem.TooLong,
        $"{item.Name} can be borrowed for up to {item.MaxDays} days at a time.");
    }

    var blocked = blockedDays.Where(wanted.Contains).Order().ToList();
    if (blocked.Count > 0)
    {
      return AvailabilityResult.Refused(AvailabilityProblem.BlockedDay,
        $"{item.Name} isn't available on {blocked[0]:d MMM yyyy}.");
    }

    if (taken.Any(wanted.Overlaps))
    {
      return AvailabilityResult.Refused(AvailabilityProblem.DatesTaken,
        "Some of those days are already booked.");
    }

    return AvailabilityResult.Allowed;
  }

  // Only the extra days need checking: from the current return day to the new one
  public static AvailabilityResult CheckExtension(
    Item item,
    Booking booking,
    DateOnly newEnd,
    IEnumerable<DateRange> takenByOthers,
    IEnumerable<DateOnly> blockedDays)
  {
    if (newEnd <= booking.EndDate)
    {
      return AvailabilityResult.Refused(AvailabilityProblem.InvalidDates,
        "The new return day must be after the current one.");
    }

    if (new DateRange(booking.StartDate, newEnd).Days > item.MaxDays)
    {
      return AvailabilityResult.Refused(AvailabilityProblem.TooLong,
        $"{item.Name} can be borrowed for up to {item.MaxDays} days in total.");
    }

    var extra = new DateRange(booking.EndDate, newEnd);

    var blocked = blockedDays.Where(extra.Contains).Order().ToList();
    if (blocked.Count > 0)
    {
      return AvailabilityResult.Refused(AvailabilityProblem.BlockedDay,
        $"{item.Name} isn't available on {blocked[0]:d MMM yyyy}.");
    }

    if (takenByOthers.Any(extra.Overlaps))
    {
      return AvailabilityResult.Refused(AvailabilityProblem.DatesTaken,
        "Someone else has it booked straight after you.");
    }

    return AvailabilityResult.Allowed;
  }

  // One entry per day from 'from' to 'to' (both included), for the calendar
  public static IReadOnlyList<DayAvailability> GetCalendar(
    DateOnly from,
    DateOnly to,
    IEnumerable<DateRange> taken,
    IEnumerable<DateOnly> blockedDays)
  {
    var takenList = taken.ToList();
    var blocked = blockedDays.ToHashSet();
    var days = new List<DayAvailability>();

    for (var day = from; day <= to; day = day.AddDays(1))
    {
      var state = blocked.Contains(day) ? DayState.Blocked
        : takenList.Any(r => r.Contains(day)) ? DayState.Booked
        : DayState.Free;

      days.Add(new DayAvailability(day, state));
    }

    return days;
  }
}
