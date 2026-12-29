using ShedShare.Core.Availability;
using ShedShare.Core.Entities;

namespace ShedShare.Core.Tests.Availability;

public class AvailabilityCheckerTests
{
  private static readonly DateOnly Today = new(2027, 1, 1);

  private static DateOnly Jan(int day) => new(2027, 1, day);

  private static Item Ladder(int maxDays = 3) => new()
  {
    Id = 1,
    OwnerId = "aroha",
    Name = "Ladder",
    Category = "Ladders",
    MaxDays = maxDays,
  };

  private static AvailabilityResult Check(
    int start, int end, DateRange[]? taken = null, DateOnly[]? blocked = null, string borrower = "ben") =>
    AvailabilityChecker.Check(Ladder(), borrower, Jan(start), Jan(end), Today, taken ?? [], blocked ?? []);

  [Fact]
  public void Free_days_are_allowed()
  {
    Assert.True(Check(5, 7).IsAllowed);
  }

  [Fact]
  public void Return_day_must_be_after_pick_up_day()
  {
    Assert.Equal(AvailabilityProblem.InvalidDates, Check(7, 7).Problem);
    Assert.Equal(AvailabilityProblem.InvalidDates, Check(7, 6).Problem);
  }

  [Fact]
  public void Pick_up_day_cannot_be_in_the_past()
  {
    var result = AvailabilityChecker.Check(
      Ladder(), "ben", new DateOnly(2026, 12, 31), Jan(2), Today, [], []);

    Assert.Equal(AvailabilityProblem.StartInPast, result.Problem);
  }

  [Fact]
  public void Picking_up_today_is_allowed()
  {
    Assert.True(Check(1, 2).IsAllowed);
  }

  [Fact]
  public void You_cannot_book_your_own_item()
  {
    Assert.Equal(AvailabilityProblem.OwnItem, Check(5, 7, borrower: "aroha").Problem);
  }

  [Theory]
  [InlineData(1, true)]
  [InlineData(3, true)]  // exactly the limit
  [InlineData(4, false)] // one day over
  public void Bookings_cannot_be_longer_than_the_item_allows(int days, bool allowed)
  {
    Assert.Equal(allowed, Check(5, 5 + days).IsAllowed);
  }

  [Fact]
  public void A_blocked_day_inside_the_booking_is_refused()
  {
    var result = Check(5, 8, blocked: [Jan(6)]);

    Assert.Equal(AvailabilityProblem.BlockedDay, result.Problem);
  }

  [Fact]
  public void A_blocked_return_day_is_fine_because_it_comes_back_that_morning()
  {
    Assert.True(Check(5, 8, blocked: [Jan(8)]).IsAllowed);
  }
  [Fact]
  public void Overlapping_an_existing_booking_is_refused()
  {
    var result = Check(5, 8, taken: [new DateRange(Jan(7), Jan(9))]);

    Assert.Equal(AvailabilityProblem.DatesTaken, result.Problem);
  }

  [Fact]
  public void Back_to_back_bookings_are_allowed()
  {
    // Someone returns on the 5th, we pick up on the 5th, and the next person picks up on the 7th
    DateRange[] taken = [new(Jan(3), Jan(5)), new(Jan(7), Jan(9))];

    Assert.True(Check(5, 7, taken: taken).IsAllowed);
  }

  [Fact]
  public void Only_bookings_that_still_hold_their_days_count_as_taken()
  {
    Booking Make(int id, BookingStatus status) => new()
    {
      Id = id, ItemId = 1, BorrowerId = "ben", StartDate = Jan(5), EndDate = Jan(7), Status = status,
    };

    Booking[] bookings =
    [
      Make(1, BookingStatus.Cancelled),
      Make(2, BookingStatus.Declined),
      Make(3, BookingStatus.Returned),
      Make(4, BookingStatus.Approved),
    ];

    var taken = AvailabilityChecker.TakenRanges(bookings).ToList();

    Assert.Single(taken);
    Assert.Empty(AvailabilityChecker.TakenRanges(bookings, exceptBookingId: 4));
  }

  [Fact]
  public void Calendar_marks_each_day()
  {
    var days = AvailabilityChecker.GetCalendar(
      Jan(1), Jan(5), [new DateRange(Jan(2), Jan(4))], [Jan(5)]);

    Assert.Equal(
      [DayState.Free, DayState.Booked, DayState.Booked, DayState.Free, DayState.Blocked],
      days.Select(d => d.State));
  }
}
