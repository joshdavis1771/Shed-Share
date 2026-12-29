using ShedShare.Core.Entities;

namespace ShedShare.Core.Repositories;

public interface IHandoverRepository
{
  Task<Handover?> GetAsync(int bookingId, HandoverKind kind);
  Task<IReadOnlyList<Handover>> GetForBookingAsync(int bookingId);
  Task AddAsync(Handover handover);
  Task UpdateAsync(Handover handover);
}
