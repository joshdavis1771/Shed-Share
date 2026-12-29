using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IMembershipRepository
{
  Task<Membership?> GetAsync(int groupId, string userId);
  Task<IReadOnlyList<Membership>> GetForGroupAsync(int groupId);
  Task<bool> ShareAGroupAsync(string userId, string otherUserId);
  Task AddAsync(Membership membership);
  Task UpdateAsync(Membership membership);
  Task RemoveAsync(Membership membership);
}
