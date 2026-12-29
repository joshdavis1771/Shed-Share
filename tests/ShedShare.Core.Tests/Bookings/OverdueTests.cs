using Microsoft.Extensions.Time.Testing;
using ShedShare.Core.Entities;
using ShedShare.Core.Time;

namespace ShedShare.Core.Tests.Bookings;

public class OverdueTests
{
  private static DateOnly Jan(int day) => new(2027, 1, day);

  private static Booking OutUntilThe8th(BookingStatus status = BookingStatus.PickedUp) => new()
  {
    ItemId = 1, BorrowerId = "ben", StartDate = Jan(5), EndDate = Jan(8), Status = status,
  };

  [Fact]
  public void Not_overdue_on_the_return_day_but_overdue_the_day_after()
  {
    var clock = new FakeTimeProvider(new DateTimeOffset(2027, 1, 8, 20, 0, 0, TimeSpan.Zero));
    var booking = OutUntilThe8th();

    Assert.False(booking.IsPastReturnDay(clock.Today()));

    clock.Advance(TimeSpan.FromHours(5)); // now 1am on the 9th

    Assert.True(booking.IsPastReturnDay(clock.Today()));
  }

  [Fact]
  public void Only_items_that_are_out_can_go_overdue()
  {
    var clock = new FakeTimeProvider(new DateTimeOffset(2027, 1, 20, 9, 0, 0, TimeSpan.Zero));

    Assert.False(OutUntilThe8th(BookingStatus.Returned).IsPastReturnDay(clock.Today()));
    Assert.False(OutUntilThe8th(BookingStatus.Approved).IsPastReturnDay(clock.Today()));
  }

  [Fact]
  public void Today_follows_the_local_time_zone()
  {
    // 11:30am UTC on the 8th is already 12:30am on the 9th in Auckland (UTC+13 in summer)
    var clock = new FakeTimeProvider(new DateTimeOffset(2027, 1, 8, 11, 30, 0, TimeSpan.Zero));
    clock.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Pacific/Auckland"));

    Assert.Equal(Jan(9), clock.Today());
  }
}
