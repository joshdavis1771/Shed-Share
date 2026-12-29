using ShedShare.Api.Contracts;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Api.Views;

// Adds item and borrower names to a list of bookings, with two queries rather than one per booking
public class BookingViews(IItemRepository items, IUserDirectory users)
{
  public async Task<IReadOnlyList<BookingDetailResponse>> DescribeAsync(IReadOnlyList<Booking> bookings)
  {
    if (bookings.Count == 0) return [];

    var itemsById = (await items.GetByIdsAsync(bookings.Select(b => b.ItemId))).ToDictionary(i => i.Id);
    var names = await users.GetDisplayNamesAsync(bookings.Select(b => b.BorrowerId));

    return bookings
      .Select(b => BookingDetailResponse.From(b, itemsById[b.ItemId], names.GetValueOrDefault(b.BorrowerId, "Unknown")))
      .ToList();
  }
}
