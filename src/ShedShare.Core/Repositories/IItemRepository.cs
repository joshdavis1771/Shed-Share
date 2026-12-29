using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IItemRepository
{
  Task<IReadOnlyList<Item>> GetByGroupAsync(int groupId, string? category);
  Task<Item?> GetByIdAsync(int id);
  Task AddAsync(Item item);
  Task UpdateAsync(Item item);
  Task DeleteAsync(Item item);

  Task<IReadOnlyList<DateOnly>> GetBlockedDaysAsync(int itemId);
  Task AddBlockedDayAsync(BlockedDay blockedDay);
  Task RemoveBlockedDayAsync(int itemId, DateOnly day);
  Task<IReadOnlyList<Photo>> GetPhotosAsync(int itemId);
  Task AddPhotoAsync(Photo photo);
  Task<IReadOnlyList<Item>> GetByIdsAsync(IEnumerable<int> ids);
}
