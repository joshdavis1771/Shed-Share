using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IGroupRepository
{
  Task<IReadOnlyList<Group>> GetAllAsync();
  Task<Group?> GetByIdAsync(int id);
  Task AddAsync(Group group);
}
