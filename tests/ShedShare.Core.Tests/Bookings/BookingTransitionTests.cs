using ShedShare.Core.Bookings;
using ShedShare.Core.Entities;
using ShedShare.Core.Exceptions;

namespace ShedShare.Core.Tests.Bookings;

public class BookingTransitionTests
{
  [Theory]
  [InlineData(BookingStatus.Requested, BookingStatus.Approved)]
  [InlineData(BookingStatus.Requested, BookingStatus.Declined)]
  [InlineData(BookingStatus.Requested, BookingStatus.Cancelled)]
  [InlineData(BookingStatus.Approved, BookingStatus.PickedUp)]
  [InlineData(BookingStatus.Approved, BookingStatus.Cancelled)]
  [InlineData(BookingStatus.PickedUp, BookingStatus.Returned)]
  [InlineData(BookingStatus.PickedUp, BookingStatus.Overdue)]
  [InlineData(BookingStatus.Overdue, BookingStatus.Returned)]
  public void One_step_forward_is_allowed(BookingStatus from, BookingStatus to)
  {
    Assert.True(BookingTransitions.IsAllowed(from, to));
  }

  [Theory]
  [InlineData(BookingStatus.Requested, BookingStatus.PickedUp)]  // skips approval
  [InlineData(BookingStatus.Requested, BookingStatus.Returned)]
  [InlineData(BookingStatus.Approved, BookingStatus.Returned)]   // skips pick-up
  [InlineData(BookingStatus.Approved, BookingStatus.Declined)]
  [InlineData(BookingStatus.PickedUp, BookingStatus.Cancelled)]  // too late to cancel
  [InlineData(BookingStatus.Returned, BookingStatus.PickedUp)]   // no going back
  [InlineData(BookingStatus.Cancelled, BookingStatus.Approved)]
  [InlineData(BookingStatus.Declined, BookingStatus.Approved)]
  [InlineData(BookingStatus.Overdue, BookingStatus.PickedUp)]
  public void Skipping_or_going_back_is_refused(BookingStatus from, BookingStatus to)
  {
    Assert.False(BookingTransitions.IsAllowed(from, to));
  }

  [Fact]
  public void Returning_records_when_it_came_back()
  {
    var booking = NewBooking(BookingStatus.PickedUp);
    var at = new DateTimeOffset(2027, 1, 8, 9, 30, 0, TimeSpan.Zero);

    booking.MarkReturned(at);

    Assert.Equal(BookingStatus.Returned, booking.Status);
    Assert.Equal(at, booking.ReturnedAt);
  }

  [Fact]
  public void A_refused_move_throws_a_conflict_and_leaves_the_status_alone()
  {
    var booking = NewBooking(BookingStatus.Requested);

    var ex = Assert.Throws<ShedShareException>(booking.MarkPickedUp);

    Assert.Equal(ErrorKind.Conflict, ex.Kind);
    Assert.Equal(BookingStatus.Requested, booking.Status);
  }

  private static Booking NewBooking(BookingStatus status) => new()
  {
    ItemId = 1,
    BorrowerId = "ben",
    StartDate = new DateOnly(2027, 1, 5),
    EndDate = new DateOnly(2027, 1, 8),
    Status = status,
  };
}
