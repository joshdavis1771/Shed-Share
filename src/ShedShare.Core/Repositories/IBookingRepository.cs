using ShedShare.Core.Entities;
namespace ShedShare.Core.Repositories;

public interface IItemBookingRepository
{
  Task<IReadOnlyList<Item>>GetByItemAsync(int itemId);
  Task<Booking?>GetByAsync(int id);
  Task AddAsync(Booking booking);
}