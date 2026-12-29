using ShedShare.Core.Notifications;
using ShedShare.Core.Repositories;
using ShedShare.Core.Time;

namespace ShedShare.Core.Services;

// The hourly job's work, kept in Core so tests can run it with a fake clock
public class SweepService(
  IBookingRepository bookings,
  IItemRepository items,
  WaitlistService waitlistService,
  INotifier notifier,
  TimeProvider clock)
{
  public async Task<int> MarkOverdueAsync()
  {
    var today = clock.Today();
    var late = await bookings.GetPickedUpEndingBeforeAsync(today);

    foreach (var booking in late)
    {
      booking.MarkOverdue();
    }
    if (late.Count == 0) return 0;

    await bookings.SaveChangesAsync();

    foreach (var booking in late)
    {
      var item = await items.GetByIdAsync(booking.ItemId);
      await notifier.NotifyAsync(booking.BorrowerId,
        $"{item?.Name ?? "An item you borrowed"} was due back on {booking.EndDate:d MMM}. Please return it.");
    }

    return late.Count;
  }

  public Task<int> ExpireOffersAsync() => waitlistService.ExpireOffersAsync();
}
