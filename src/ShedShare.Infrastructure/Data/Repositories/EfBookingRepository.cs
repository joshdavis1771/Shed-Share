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

  public Task<Booking?> GetByIdAsync(int id) =>
    db.Bookings.FirstOrDefaultAsync(b => b.Id == id);

  public async Task AddAsync(Booking booking)
  {
    db.Bookings.Add(booking);
    await db.SaveChangesAsync();
  }
}
