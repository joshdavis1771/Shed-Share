using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IBookingRepository
{
  Task<IReadOnlyList<Booking>> GetByItemAsync(int itemId);
  Task<IReadOnlyList<Booking>> GetByBorrowerAsync(string borrowerId);
  Task<IReadOnlyList<Booking>> GetPickedUpEndingBeforeAsync(DateOnly day);
  Task<Booking?> GetByIdAsync(int id);
  Task AddAsync(Booking booking);
  Task UpdateAsync(Booking booking);
  Task SaveChangesAsync();
  Task<IReadOnlyList<Booking>> GetForOwnerAsync(string ownerId);
}
