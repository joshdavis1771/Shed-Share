using ShedShare.Core.Entities;

namespace ShedShare.Api.Contracts;

public record HandoverRequest(HandoverKind Kind, string? Note, string? PhotoBlobPath = null);

public record HandoverResponse(
  int Id,
  int BookingId,
  HandoverKind Kind,
  string? Note,
  Uri? PhotoUrl,
  bool OwnerConfirmed,
  bool BorrowerConfirmed,
  bool IsComplete)
{
  public static HandoverResponse From(Handover h, Uri? photoUrl = null) => new(
    h.Id, h.BookingId, h.Kind, h.Note, photoUrl, h.OwnerConfirmed, h.BorrowerConfirmed, h.IsComplete);
}
