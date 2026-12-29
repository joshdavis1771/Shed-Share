using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.Data.Repositories;

public class EfMembershipRepository(ShedShareDbContext db) : IMembershipRepository
{
  public Task<Membership?> GetAsync(int groupId, string userId) =>
    db.Memberships.FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == userId);

  public async Task<IReadOnlyList<Membership>> GetForGroupAsync(int groupId) =>
    await db.Memberships.AsNoTracking()
      .Where(m => m.GroupId == groupId)
      .ToListAsync();

  public Task<bool> ShareAGroupAsync(string userId, string otherUserId) =>
    db.Memberships.AnyAsync(m =>
      m.UserId == userId &&
      db.Memberships.Any(o => o.GroupId == m.GroupId && o.UserId == otherUserId));

  public async Task AddAsync(Membership membership)
  {
    db.Memberships.Add(membership);
    await db.SaveChangesAsync();
  }

  public async Task UpdateAsync(Membership membership) => await db.SaveChangesAsync();

  public async Task RemoveAsync(Membership membership)
  {
    db.Memberships.Remove(membership);
    await db.SaveChangesAsync();
  }
}
