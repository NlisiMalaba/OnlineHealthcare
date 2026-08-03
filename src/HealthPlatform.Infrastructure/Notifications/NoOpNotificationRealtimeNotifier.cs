using HealthPlatform.Application.Notifications.Realtime;

namespace HealthPlatform.Infrastructure.Notifications;

/// <summary>
/// Default no-op used outside the API host (unit tests, workers without SignalR).
/// </summary>
public sealed class NoOpNotificationRealtimeNotifier : INotificationRealtimeNotifier
{
    public Task PublishAsync(InAppNotificationRealtimeDto notification, CancellationToken ct) =>
        Task.CompletedTask;
}
