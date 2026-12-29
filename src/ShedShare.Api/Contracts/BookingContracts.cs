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

// A booking with the names a screen needs
public record BookingDetailResponse(
  int Id,
  int ItemId,
  string ItemName,
  string OwnerId,
  string BorrowerId,
  string BorrowerName,
  DateOnly StartDate,
  DateOnly EndDate,
  BookingStatus Status,
  DateTimeOffset? ReturnedAt)
{
  public static BookingDetailResponse From(Booking b, Item item, string borrowerName) => new(
    b.Id, b.ItemId, item.Name, item.OwnerId, b.BorrowerId, borrowerName,
    b.StartDate, b.EndDate, b.Status, b.ReturnedAt);
}
