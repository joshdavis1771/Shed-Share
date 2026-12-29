using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;
namespace ShedShare.Infrastructure.Data.Repositories;
public class EfGroupRepository(ShedShareDbContext db) : IGroupRepository
{
  public async Task<IReadOnlyList<Group>> GetForUserAsync(string userId) =>
    await db.Groups.AsNoTracking()
        .Where(g => g.Memberships.Any(m => m.UserId == userId))
        .OrderBy(g => g.Name)
        .ToListAsync();

  public Task<Group?> GetByIdAsync(int id) =>
  db.Groups.FirstOrDefaultAsync(g => g.Id == id);

  public Task<Group?> GetByInviteCodeAsync(string inviteCode) =>
  db.Groups.FirstOrDefaultAsync(g => g.InviteCode == inviteCode);

  public Task<bool> InviteCodeExistsAsync(string inviteCode) =>
  db.Groups.AnyAsync(g => g.InviteCode == inviteCode);

  public async Task AddAsync(Group group)
    {
     db.Groups.Add(group); // also adds anything in group.Memberships
     await db.SaveChangesAsync();
    }
}