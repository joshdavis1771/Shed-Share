namespace ShedShare.Core.Time;

public static class ClockExtensions
{
  // "Today" in the server's time zone. In Azure we set TZ=Pacific/Auckland (Stage 8).
  public static DateOnly Today(this TimeProvider clock) =>
    DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
}
