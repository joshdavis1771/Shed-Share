using ShedShare.Core.Availability;
using ShedShare.Core.Entities;
using ShedShare.Core.Exceptions;

namespace ShedShare.Core.Tests.Availability;

public class ExtensionTests
{
  private static DateOnly Jan(int day) => new(2027, 1, day);

  private static readonly Item Ladder = new()
  {
    Id = 1, OwnerId = "aroha", Name = "Ladder", Category = "Ladders", MaxDays = 5,
  };

  // Ben has it from the 5th, back on the 7th
  private static Booking BensBooking(BookingStatus status = BookingStatus.PickedUp) => new()
  {
    Id = 10, ItemId = 1, BorrowerId = "ben", StartDate = Jan(5), EndDate = Jan(7), Status = status,
  };

  private static AvailabilityResult Extend(int newEnd, DateRange[]? others = null, DateOnly[]? blocked = null) =>
    AvailabilityChecker.CheckExtension(Ladder, BensBooking(), Jan(newEnd), others ?? [], blocked ?? []);

  [Fact]
  public void Free_extra_days_are_allowed()
  {
    Assert.True(Extend(9).IsAllowed);
  }

  [Fact]
  public void Someone_booked_straight_after_stops_it()
  {
    Assert.Equal(AvailabilityProblem.DatesTaken, Extend(9, others: [new DateRange(Jan(8), Jan(10))]).Problem);
  }

  [Fact]
  public void The_next_person_can_still_pick_up_on_the_new_return_day()
  {
    Assert.True(Extend(8, others: [new DateRange(Jan(8), Jan(10))]).IsAllowed);
  }

  [Fact]
  public void The_whole_booking_still_has_to_fit_the_limit()
  {
    Assert.Equal(AvailabilityProblem.TooLong, Extend(11).Problem); // 6 days, limit is 5
    Assert.True(Extend(10).IsAllowed);                             // exactly 5
  }

  [Fact]
  public void The_new_return_day_must_be_later()
  {
    Assert.Equal(AvailabilityProblem.InvalidDates, Extend(7).Problem);
  }

  [Fact]
  public void A_blocked_extra_day_is_refused()
  {
    Assert.Equal(AvailabilityProblem.BlockedDay, Extend(9, blocked: [Jan(8)]).Problem);
  }

  [Fact]
  public void A_returned_booking_cannot_be_extended()
  {
    var booking = BensBooking(BookingStatus.Returned);

    var ex = Assert.Throws<ShedShareException>(() => booking.Extend(Jan(9)));

    Assert.Equal(ErrorKind.Conflict, ex.Kind);
  }
}
