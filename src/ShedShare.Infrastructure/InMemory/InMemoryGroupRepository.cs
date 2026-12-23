using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.InMemory;

// Stage 1 only. Data is lost when the API stops. Replaced by EF Core in Stage 2.
public class InMemoryGroupRepository : IGroupRepository
{
  private readonly List<Group> _groups = [];
  private readonly Lock _lock = new();
  private int _nextId = 1;

  public Task<IReadOnlyList<Group>> GetAllAsync()
  {
    lock (_lock)
    {
      return Task.FromResult<IReadOnlyList<Group>>(_groups.ToList());
    }
  }

  public Task<Group?> GetByIdAsync(int id)
  {
    lock (_lock)
    {
      return Task.FromResult(_groups.FirstOrDefault(g => g.Id == id));
    }
  }

  public Task AddAsync(Group group)
  {
    lock (_lock)
    {
      group.Id = _nextId++;
      _groups.Add(group);
    }
    return Task.CompletedTask;
  }
}
