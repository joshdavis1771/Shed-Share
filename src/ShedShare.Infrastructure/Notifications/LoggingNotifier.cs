using Microsoft.Extensions.Logging;
using ShedShare.Core.Notifications;

namespace ShedShare.Infrastructure.Notifications;

public class LoggingNotifier(ILogger<LoggingNotifier> logger) : INotifier
{
  public Task NotifyAsync(string userId, string message)
  {
    logger.LogInformation("Notify {UserId}: {Message}", userId, message);
    return Task.CompletedTask;
  }
}
