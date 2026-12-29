using ShedShare.Core.Exceptions;

namespace ShedShare.Core.Availability;

public enum AvailabilityProblem
{
  None,
  InvalidDates,
  StartInPast,
  OwnItem,
  TooLong,
  BlockedDay,
  DatesTaken
}

public record AvailabilityResult(AvailabilityProblem Problem, string? Reason)
{
  public bool IsAllowed => Problem == AvailabilityProblem.None;

  public static AvailabilityResult Allowed { get; } = new(AvailabilityProblem.None, null);

  public static AvailabilityResult Refused(AvailabilityProblem problem, string reason) => new(problem, reason);

  // Days that are taken are a 409 (someone else got there first); anything else is a 400
  public void ThrowIfRefused()
  {
    if (IsAllowed) return;

    throw Problem is AvailabilityProblem.BlockedDay or AvailabilityProblem.DatesTaken
      ? ShedShareException.Conflict(Reason!)
      : ShedShareException.BadRequest(Reason!);
  }
}
