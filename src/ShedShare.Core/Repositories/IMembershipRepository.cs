using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IMembershipRepository
{
  Task<Membership?> GetAsync(int groupId, string userId);
  Task AddAsync(Membership membership);
}
