namespace ShedShare.Core.Notifications;

// Logs for now. The stretch goals swap in email or SignalR without touching the rules.
public interface INotifier
{
  Task NotifyAsync(string userId, string message);
}
