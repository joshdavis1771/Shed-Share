using ShedShare.Core.Availability;

namespace ShedShare.Core.Entities;

public class WaitlistEntry
{
  public static readonly TimeSpan OfferLength = TimeSpan.FromHours(24);

  public int Id { get; set; }
  public int ItemId { get; set; }
  public required string UserId { get; set; }
  public DateOnly StartDate { get; set; }
  public DateOnly EndDate { get; set; }
  public int Position { get; set; }

  // Null until this person is offered the slot
  public DateTimeOffset? OfferExpiresAt { get; set; }

  public DateRange Dates => new(StartDate, EndDate);
  public bool HasOffer => OfferExpiresAt is not null;

  public bool OfferIsActive(DateTimeOffset now) => OfferExpiresAt > now;

  public void MakeOffer(DateTimeOffset now) => OfferExpiresAt = now + OfferLength;
}
