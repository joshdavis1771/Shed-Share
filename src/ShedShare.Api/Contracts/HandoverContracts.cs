using ShedShare.Core.Entities;

namespace ShedShare.Api.Contracts;

public record HandoverRequest(HandoverKind Kind, string? Note);

public record HandoverResponse(
  int Id,
  int BookingId,
  HandoverKind Kind,
  string? Note,
  bool OwnerConfirmed,
  bool BorrowerConfirmed,
  bool IsComplete)
{
  public static HandoverResponse From(Handover h) => new(
    h.Id, h.BookingId, h.Kind, h.Note, h.OwnerConfirmed, h.BorrowerConfirmed, h.IsComplete);
}
