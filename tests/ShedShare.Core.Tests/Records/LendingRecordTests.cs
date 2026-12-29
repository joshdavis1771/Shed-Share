using ShedShare.Core.Entities;
using ShedShare.Core.Records;

namespace ShedShare.Core.Tests.Records;

public class LendingRecordTests
{
  private static DateOnly Jan(int day) => new(2027, 1, day);
  private static Booking Booking(string borrower, BookingStatus status, DateTimeOffset? returnedAt = null) => new()
  {
    ItemId = 1, BorrowerId = borrower, StartDate = Jan(5), EndDate = Jan(8), Status = status, ReturnedAt = returnedAt,
  };

  private static DateTimeOffset Utc(int day, int hour) => new(2027, 1, day, hour, 0, 0, TimeSpan.Zero);

  [Fact]
  public void Counts_on_time_late_and_overdue()
  {
    Booking[] bookings =
    [
      Booking("ben", BookingStatus.Returned, Utc(8, 10)), // on the return day
      Booking("ben", BookingStatus.Returned, Utc(9, 10)), // a day late
      Booking("ben", BookingStatus.Overdue),
      Booking("ben", BookingStatus.PickedUp),
      Booking("ben", BookingStatus.Cancelled),            // never borrowed
      Booking("ben", BookingStatus.Requested),
      Booking("chloe", BookingStatus.Returned, Utc(9, 10)), // someone else's
    ];

    var record = LendingRecord.For("ben", bookings, TimeZoneInfo.Utc);

    Assert.Equal(new LendingRecord("ben", Borrowed: 4, ReturnedOnTime: 1, ReturnedLate: 1, CurrentlyOverdue: 1), record);
  }

  [Fact]
  public void Late_is_judged_in_local_time()
  {
    // 8pm UTC on the 8th is 9am on the 9th in Auckland
    var booking = Booking("ben", BookingStatus.Returned, Utc(8, 20));
    var auckland = TimeZoneInfo.FindSystemTimeZoneById("Pacific/Auckland");

    Assert.False(booking.WasReturnedLate(TimeZoneInfo.Utc));
    Assert.True(booking.WasReturnedLate(auckland));
  }
}
