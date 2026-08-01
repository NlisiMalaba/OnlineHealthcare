using MediatR;

namespace HealthPlatform.Application.Admin.Configuration.Notifications;

public sealed record PlatformConfigurationUpdatedNotification(
    Guid ConfigurationId,
    Guid UpdatedByAdminUserId,
    DateTime UpdatedAtUtc,
    DateTime OccurredAtUtc) : INotification;
