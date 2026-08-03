namespace HealthPlatform.Application.Notifications.Realtime;

public static class NotificationHubEvents
{
    public const string NotificationReceived = "notificationReceived";
}

public static class NotificationGroupNames
{
    public static string ForUser(Guid userId) => $"notifications:user:{userId:N}";
}

public sealed record InAppNotificationRealtimeDto(
    Guid NotificationId,
    Guid? UserId,
    string EventType,
    string Title,
    string Body,
    string Criticality,
    DateTime DeliveredAtUtc,
    IReadOnlyDictionary<string, string>? Data = null);

public interface INotificationRealtimeNotifier
{
    Task PublishAsync(InAppNotificationRealtimeDto notification, CancellationToken ct);
}
