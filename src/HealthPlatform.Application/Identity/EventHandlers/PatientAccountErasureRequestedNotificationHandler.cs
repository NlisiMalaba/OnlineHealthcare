using HealthPlatform.Application.Identity.Notifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.Identity.EventHandlers;

/// <summary>
/// Downstream hook for patient erasure (Mongo soft-delete, search purge, etc.).
/// PII anonymization and login restriction already completed in the command handler.
/// </summary>
public sealed class PatientAccountErasureRequestedNotificationHandler(
    ILogger<PatientAccountErasureRequestedNotificationHandler> logger)
    : INotificationHandler<PatientAccountErasureRequestedNotification>
{
    public Task Handle(PatientAccountErasureRequestedNotification notification, CancellationToken ct)
    {
        logger.LogInformation(
            "Patient account erasure event processed for patient {PatientId} at {ErasedAtUtc}.",
            notification.PatientId,
            notification.ErasedAtUtc);
        return Task.CompletedTask;
    }
}
