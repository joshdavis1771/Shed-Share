using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.Data.Repositories;

public class EfBookingRepository(ShedShareDbContext db) : IBookingRepository
{
  public async Task<IReadOnlyList<Booking>> GetByItemAsync(int itemId) =>
    await db.Bookings.AsNoTracking()
      .Where(b => b.ItemId == itemId)
      .OrderBy(b => b.StartDate)
      .ToListAsync();

  public async Task<IReadOnlyList<Booking>> GetByBorrowerAsync(string borrowerId) =>
    await db.Bookings.AsNoTracking()
      .Where(b => b.BorrowerId == borrowerId)
      .OrderByDescending(b => b.StartDate)
      .ToListAsync();

  // Tracked, so the sweep can mark them overdue and save
  public async Task<IReadOnlyList<Booking>> GetPickedUpEndingBeforeAsync(DateOnly day) =>
    await db.Bookings
      .Where(b => b.Status == BookingStatus.PickedUp && b.EndDate < day)
      .ToListAsync();

  public Task<Booking?> GetByIdAsync(int id) =>
    db.Bookings.FirstOrDefaultAsync(b => b.Id == id);

  public async Task AddAsync(Booking booking)
  {
    db.Bookings.Add(booking);
    await db.SaveChangesAsync();
  }

  public async Task UpdateAsync(Booking booking) => await db.SaveChangesAsync();

  public async Task SaveChangesAsync() => await db.SaveChangesAsync();

  // Bookings on things I own
  public async Task<IReadOnlyList<Booking>> GetForOwnerAsync(string ownerId) =>
    await db.Bookings.AsNoTracking()
      .Where(b => db.Items.Any(i => i.Id == b.ItemId && i.OwnerId == ownerId))
      .OrderByDescending(b => b.StartDate)
      .ToListAsync();
}
