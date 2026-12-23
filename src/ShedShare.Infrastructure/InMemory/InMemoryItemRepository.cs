using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.InMemory;

public class InMemoryItemRepository : IItemRepository
{
    private readonly List<Item> _items = [];
    private readonly Lock _lock = new();
    private int _nextId = 1;

    public Task<IReadOnlyList<Item>> GetByGroupAsync(int groupId, string? category)
    {
        lock (_lock)
        {
            var items = _items
                .Where(i => i.GroupId == groupId)
                .Where(i => category is null || i.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return Task.FromResult<IReadOnlyList<Item>>(items);
        }
    }

    public Task<Item?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_items.FirstOrDefault(i => i.Id == id));
        }
    }

    public Task AddAsync(Item item)
    {
        lock (_lock)
        {
            item.Id = _nextId++;
            _items.Add(item);
        }
        return Task.CompletedTask;
    }

    // The controller has already changed the object in the list, so there's nothing to save.
    public Task UpdateAsync(Item item) => Task.CompletedTask;

    public Task DeleteAsync(Item item)
    {
        lock (_lock)
        {
            _items.Remove(item);
        }
        return Task.CompletedTask;
    }
}