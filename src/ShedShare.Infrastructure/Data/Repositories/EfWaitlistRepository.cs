using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.Data.Repositories;

public class EfWaitlistRepository(ShedShareDbContext db) : IWaitlistRepository
{
  // Tracked, because offers are made by changing these and saving
  public async Task<IReadOnlyList<WaitlistEntry>> GetForItemAsync(int itemId) =>
    await db.WaitlistEntries
      .Where(e => e.ItemId == itemId)
      .OrderBy(e => e.Position)
      .ToListAsync();

  public Task<WaitlistEntry?> GetAsync(int itemId, string userId) =>
    db.WaitlistEntries.FirstOrDefaultAsync(e => e.ItemId == itemId && e.UserId == userId);

  public async Task<IReadOnlyList<WaitlistEntry>> GetStaleAsync(DateTimeOffset now, DateOnly today) =>
    await db.WaitlistEntries
      .Where(e => e.OfferExpiresAt <= now || e.StartDate < today)
      .ToListAsync();

  public async Task AddAsync(WaitlistEntry entry)
  {
    db.WaitlistEntries.Add(entry);
    await db.SaveChangesAsync();
  }

  public async Task RemoveAsync(WaitlistEntry entry)
  {
    db.WaitlistEntries.Remove(entry);
    await db.SaveChangesAsync();
  }

  public async Task RemoveRangeAsync(IEnumerable<WaitlistEntry> entries)
  {
    db.WaitlistEntries.RemoveRange(entries);
    await db.SaveChangesAsync();
  }

  public async Task SaveChangesAsync() => await db.SaveChangesAsync();
}
