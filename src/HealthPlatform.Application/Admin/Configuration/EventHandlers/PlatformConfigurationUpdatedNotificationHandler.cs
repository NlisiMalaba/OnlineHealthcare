using HealthPlatform.Application.Admin.Configuration.Notifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.Admin.Configuration.EventHandlers;

public sealed class PlatformConfigurationUpdatedNotificationHandler(
    ILogger<PlatformConfigurationUpdatedNotificationHandler> logger)
    : INotificationHandler<PlatformConfigurationUpdatedNotification>
{
    public Task Handle(PlatformConfigurationUpdatedNotification notification, CancellationToken ct)
    {
        logger.LogInformation(
            "Platform configuration {ConfigurationId} updated by admin {AdminUserId} at {UpdatedAtUtc}.",
            notification.ConfigurationId,
            notification.UpdatedByAdminUserId,
            notification.UpdatedAtUtc);
        return Task.CompletedTask;
    }
}
