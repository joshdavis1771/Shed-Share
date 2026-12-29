using ShedShare.Core.Entities;
namespace ShedShare.Api.Contracts;

public record CreateBookingRequest(DateOnly StartDate, DateOnly EndDate);

public record ExtendBookingRequest(DateOnly NewEndDate);

public record BookingResponse(
  int Id,
  int ItemId,
  string BorrowerId,
  DateOnly StartDate,
  DateOnly EndDate,
  BookingStatus Status,
  DateTimeOffset? ReturnedAt
)
{
  public static BookingResponse From(Booking booking) => new(
    booking.Id, booking.ItemId, booking.BorrowerId, booking.StartDate,
    booking.EndDate, booking.Status, booking.ReturnedAt);
}
