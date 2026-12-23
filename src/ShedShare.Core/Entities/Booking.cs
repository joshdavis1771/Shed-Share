namespace ShedShare.Core.Entities;

public class Booking
{
  public int Id { get; set; }
  public int ItemId { get; set; }
  public required string BorrowerId { get; set; }

  // StartDate is the pick-up day. EndDate is the return day, and the next
  // booking may start on that same day (morning return, afternoon pick-up)
  public DateOnly StartDate { get; set; }
  public DateOnly EndDate { get; set; }
  public BookingStatus Status { get; set; } = BookingStatus.Requested;
  public DateTimeOffset? ReturnedAt { get; set; }
}