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
  public Task<Item?>GetByIdAsync(int id) =>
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
}