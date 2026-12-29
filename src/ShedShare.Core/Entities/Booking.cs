using ShedShare.Core.Bookings;
using ShedShare.Core.Exceptions;

namespace ShedShare.Core.Entities;

public class Booking
{
  public int Id { get; set; }
  public int ItemId { get; set; }
  public required string BorrowerId { get; set; }

  // StartDate is the pick-up day. EndDate is the return day, and the next
  // booking may start on that same day (morning return, afternoon pick-up).
  public DateOnly StartDate { get; set; }
  public DateOnly EndDate { get; set; }

  // Change this through the methods below, so every move is checked
  public BookingStatus Status { get; set; } = BookingStatus.Requested;
  public DateTimeOffset? ReturnedAt { get; set; }

  public void Approve() => MoveTo(BookingStatus.Approved);
  public void Decline() => MoveTo(BookingStatus.Declined);
  public void Cancel() => MoveTo(BookingStatus.Cancelled);
  public void MarkPickedUp() => MoveTo(BookingStatus.PickedUp);
  public void MarkOverdue() => MoveTo(BookingStatus.Overdue);

  public void MarkReturned(DateTimeOffset at)
  {
    MoveTo(BookingStatus.Returned);
    ReturnedAt = at;
  }

  public void Extend(DateOnly newEnd)
  {
    if (Status is not (BookingStatus.Approved or BookingStatus.PickedUp))
    {
      throw ShedShareException.Conflict("Only an approved or picked-up booking can be extended.");
    }

    EndDate = newEnd;
  }

  // It can come back any time on the return day; the day after, it's late
  public bool IsPastReturnDay(DateOnly today) =>
    Status == BookingStatus.PickedUp && today > EndDate;

  // Judged by the local date it came back, not UTC
  public bool WasReturnedLate(TimeZoneInfo zone) =>
    ReturnedAt is { } at
    && DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(at, zone).DateTime) > EndDate;

  private void MoveTo(BookingStatus next)
  {
    if (!BookingTransitions.IsAllowed(Status, next))
    {
      throw ShedShareException.Conflict($"A booking that's {Status} can't be changed to {next}.");
    }

    Status = next;
  }
}
