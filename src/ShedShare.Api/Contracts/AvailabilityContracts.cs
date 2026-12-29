using ShedShare.Core.Availability;
namespace ShedShare.Api.Contracts;

public record AvailabilityResponse(int ItemId, IReadOnlyList<DayAvailability> Days);

public record BlockDayRequest(DateOnly Day);
