using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IWaitlistRepository
{
  Task<IReadOnlyList<WaitlistEntry>> GetForItemAsync(int itemId);
  Task<WaitlistEntry?> GetAsync(int itemId, string userId);

  // Offers that have run out, and entries whose pick-up day has passed
  Task<IReadOnlyList<WaitlistEntry>> GetStaleAsync(DateTimeOffset now, DateOnly today);

  Task AddAsync(WaitlistEntry entry);
  Task RemoveAsync(WaitlistEntry entry);
  Task RemoveRangeAsync(IEnumerable<WaitlistEntry> entries);
  Task SaveChangesAsync();
}
