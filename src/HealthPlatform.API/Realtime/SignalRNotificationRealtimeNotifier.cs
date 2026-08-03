using HealthPlatform.API.Hubs;
using HealthPlatform.Application.Notifications.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace HealthPlatform.API.Realtime;

public sealed class SignalRNotificationRealtimeNotifier(IHubContext<NotificationsHub> hubContext)
    : INotificationRealtimeNotifier
{
    public Task PublishAsync(InAppNotificationRealtimeDto notification, CancellationToken ct)
    {
        if (!notification.UserId.HasValue)
        {
            return Task.CompletedTask;
        }

        return hubContext.Clients
            .Group(NotificationGroupNames.ForUser(notification.UserId.Value))
            .SendAsync(NotificationHubEvents.NotificationReceived, notification, ct);
    }
}

public static class NotificationRealtimeServiceCollectionExtensions
{
    public static IServiceCollection AddNotificationRealtime(this IServiceCollection services)
    {
        services.AddSingleton<INotificationRealtimeNotifier, SignalRNotificationRealtimeNotifier>();
        return services;
    }
}
