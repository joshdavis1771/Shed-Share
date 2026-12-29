using ShedShare.Core.Entities;

namespace ShedShare.Api.Contracts;

public record JoinWaitlistRequest(DateOnly StartDate, DateOnly EndDate);

public record WaitlistEntryResponse(
  int Id,
  int ItemId,
  string UserId,
  DateOnly StartDate,
  DateOnly EndDate,
  int Position,
  DateTimeOffset? OfferExpiresAt,
  bool HasLiveOffer)
{
  public static WaitlistEntryResponse From(WaitlistEntry e, DateTimeOffset now) => new(
    e.Id, e.ItemId, e.UserId, e.StartDate, e.EndDate, e.Position, e.OfferExpiresAt, e.OfferIsActive(now));
}
