using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IItemRepository
{
  Task<IReadOnlyList<Item>> GetByGroupAsync(int groupId, string? category);
  Task<Item?> GetByIdAsync(int id);
  Task AddAsync(Item item);
  Task UpdateAsync(Item item);
  Task DeleteAsync(Item item);
}
