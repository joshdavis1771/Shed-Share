using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.Data.Repositories;

public class EfItemRepository(ShedShareDbContext db) : IItemRepository
{
  public async Task<IReadOnlyList<Item>> GetByGroupAsync(int groupId, string? category)
  {
    var query = db.Items.AsNoTracking().Where(i => i.GroupId == groupId);

    if (!string.IsNullOrWhiteSpace(category))
    {
      query = query.Where(i => i.Category == category);
    }

    return await query.OrderBy(i => i.Name).ToListAsync();
  }

  public Task<Item?> GetByIdAsync(int id) =>
    db.Items.FirstOrDefaultAsync(i => i.Id == id);

  public async Task AddAsync(Item item)
  {
    db.Items.Add(item);
    await db.SaveChangesAsync();
  }

  public async Task UpdateAsync(Item item) => await db.SaveChangesAsync();

  public async Task DeleteAsync(Item item)
  {
    db.Items.Remove(item);
    await db.SaveChangesAsync();
  }

  public async Task<IReadOnlyList<DateOnly>> GetBlockedDaysAsync(int itemId) =>
    await db.BlockedDays.AsNoTracking()
      .Where(b => b.ItemId == itemId)
      .Select(b => b.Day)
      .OrderBy(d => d)
      .ToListAsync();

  public async Task AddBlockedDayAsync(BlockedDay blockedDay)
  {
    var exists = await db.BlockedDays.AnyAsync(b => b.ItemId == blockedDay.ItemId && b.Day == blockedDay.Day);
    if (exists) return;

    db.BlockedDays.Add(blockedDay);
    await db.SaveChangesAsync();
  }

  public async Task RemoveBlockedDayAsync(int itemId, DateOnly day) =>
    await db.BlockedDays.Where(b => b.ItemId == itemId && b.Day == day).ExecuteDeleteAsync();

  public async Task<IReadOnlyList<Photo>> GetPhotosAsync(int itemId) =>
    await db.Photos.AsNoTracking()
      .Where(p => p.ItemId == itemId)
      .OrderBy(p => p.Id)
      .ToListAsync();

  public async Task AddPhotoAsync(Photo photo)
  {
    db.Photos.Add(photo);
    await db.SaveChangesAsync();
  }

  public async Task<IReadOnlyList<Item>> GetByIdsAsync(IEnumerable<int> ids)
  {
    var idList = ids.Distinct().ToList();
    return await db.Items.AsNoTracking().Where(i => idList.Contains(i.Id)).ToListAsync();
  }
}
