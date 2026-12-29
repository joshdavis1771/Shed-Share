using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IBookingRepository
{
  Task<IReadOnlyList<Booking>> GetByItemAsync(int itemId);
  Task<Booking?> GetByIdAsync(int id);
  Task AddAsync(Booking booking);
  Task UpdateAsync(Booking booking);
}
