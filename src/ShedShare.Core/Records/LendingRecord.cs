using ShedShare.Core.Entities;

namespace ShedShare.Core.Records;

public record LendingRecord(
  string MemberId,
  int Borrowed,
  int ReturnedOnTime,
  int ReturnedLate,
  int CurrentlyOverdue)
{
  public static LendingRecord For(string memberId, IEnumerable<Booking> bookings, TimeZoneInfo zone)
  {
    var theirs = bookings.Where(b => b.BorrowerId == memberId).ToList();
    var returned = theirs.Where(b => b.Status == BookingStatus.Returned).ToList();
    var late = returned.Count(b => b.WasReturnedLate(zone));

    return new LendingRecord(
      memberId,
      Borrowed: theirs.Count(b => b.Status is BookingStatus.PickedUp or BookingStatus.Returned or BookingStatus.Overdue),
      ReturnedOnTime: returned.Count - late,
      ReturnedLate: late,
      CurrentlyOverdue: theirs.Count(b => b.Status == BookingStatus.Overdue));
  }
}
