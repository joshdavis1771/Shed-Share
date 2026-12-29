using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;
namespace ShedShare.Infrastructure.Data.Repositories;

public class EfMembershipRepository(ShedShareDbContext db) : IMembershipRepository
{
  public Task<Membership?> GetAsync(int groupId, string userId) =>
    db.Memberships.FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == userId);

  public async Task AddAsync(Membership membership)
  {
    db.Memberships.Add(membership);
    await db.SaveChangesAsync();
  }
}