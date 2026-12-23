using ShedShare.Core.Entities;
using ShedShare.Core.Repositories;

namespace ShedShare.Infrastructure.InMemory;

public class InMemoryBookingRepository : IBookingRepository
{
  private readonly List<Booking> _bookings = [];
  private readonly Lock _lock = new();
  private int _nextId = 1;

  public Task<IReadOnlyList<Booking>> GetByItemAsync(int itemId)
  {
    lock (_lock)
    {
      var bookings = _bookings
        .Where(b => b.ItemId == itemId)
        .OrderBy(b => b.StartDate)
        .ToList();
      return Task.FromResult<IReadOnlyList<Booking>>(bookings);
    }
  }

  public Task<Booking?> GetByIdAsync(int id)
  {
    lock (_lock)
    {
      return Task.FromResult(_bookings.FirstOrDefault(b => b.Id == id));
    }
  }

  public Task AddAsync(Booking booking)
  {
    lock (_lock)
    {
      booking.Id = _nextId++;
      _bookings.Add(booking);
    }
    return Task.CompletedTask;
  }
}
