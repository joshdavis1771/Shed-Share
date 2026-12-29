using Microsoft.EntityFrameworkCore;
using ShedShare.Core.Repositories;
using ShedShare.Infrastructure.Data;

namespace ShedShare.Infrastructure.Identity;

public class EfUserDirectory(ShedShareDbContext db) : IUserDirectory
{
  public async Task<IReadOnlyDictionary<string, string>> GetDisplayNamesAsync(IEnumerable<string> userIds)
  {
    var ids = userIds.Distinct().ToList();

    return await db.Users.AsNoTracking()
      .Where(u => ids.Contains(u.Id))
      .ToDictionaryAsync(u => u.Id, u => u.DisplayName != "" ? u.DisplayName : u.UserName!);
  }
}
