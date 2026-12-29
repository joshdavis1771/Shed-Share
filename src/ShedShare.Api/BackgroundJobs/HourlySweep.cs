using ShedShare.Core.Services;

namespace ShedShare.Api.BackgroundJobs;

// Runs once at start-up, then every hour: marks late bookings overdue and
// clears waiting-list offers that have run out.
public class HourlySweep(
  IServiceScopeFactory scopes,
  TimeProvider clock,
  ILogger<HourlySweep> logger) : BackgroundService
{
  private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    using var timer = new PeriodicTimer(Interval, clock);

    try
    {
      do
      {
        await RunOnceAsync();
      }
      while (await timer.WaitForNextTickAsync(stoppingToken));
    }
    catch (OperationCanceledException)
    {
      // The app is shutting down
    }
  }

  private async Task RunOnceAsync()
  {
    try
    {
      // A BackgroundService is a singleton, so it makes its own scope for the scoped DbContext
      using var scope = scopes.CreateScope();
      var sweep = scope.ServiceProvider.GetRequiredService<SweepService>();

      var overdue = await sweep.MarkOverdueAsync();
      var expired = await sweep.ExpireOffersAsync();

      logger.LogInformation(
        "Sweep done: {Overdue} bookings marked overdue, {Expired} waiting-list entries cleared",
        overdue, expired);
    }
    catch (Exception ex)
    {
      // Don't let one bad run stop the job (or the app)
      logger.LogError(ex, "Sweep failed; it will try again next hour");
    }
  }
}
