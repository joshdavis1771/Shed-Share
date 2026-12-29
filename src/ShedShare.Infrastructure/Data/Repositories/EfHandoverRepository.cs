using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.Data.Repositories;
public class EfHandoverRepository(ShedShareDbContext db) : IHandoverRepository
{
  public Task<Handover?> GetAsync(int bookingId, HandoverKind kind) =>
    db.Handovers.FirstOrDefaultAsync(h => h.BookingId == bookingId && h.Kind == kind);

  public async Task<IReadOnlyList<Handover>> GetForBookingAsync(int bookingId) =>
    await db.Handovers.AsNoTracking()
      .Where(h => h.BookingId == bookingId)
      .OrderBy(h => h.Id)
      .ToListAsync();

  public async Task AddAsync(Handover handover)
  {
    db.Handovers.Add(handover);
    await db.SaveChangesAsync();
  }

  public async Task UpdateAsync(Handover handover) => await db.SaveChangesAsync();
}
