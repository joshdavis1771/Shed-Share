using ShedShare.Core.Entities;

namespace ShedShare.Core.Bookings;

// The only moves a booking can make. Anything not listed here is refused.
public static class BookingTransitions
{
  private static readonly Dictionary<BookingStatus, BookingStatus[]> Allowed = new()
  {
    [BookingStatus.Requested] = [BookingStatus.Approved, BookingStatus.Declined, BookingStatus.Cancelled],
    [BookingStatus.Approved] = [BookingStatus.PickedUp, BookingStatus.Cancelled],
    [BookingStatus.PickedUp] = [BookingStatus.Returned, BookingStatus.Overdue],
    [BookingStatus.Overdue] = [BookingStatus.Returned],
  };

  public static bool IsAllowed(BookingStatus from, BookingStatus to) =>
    Allowed.TryGetValue(from, out var next) && next.Contains(to);
}
