using HealthPlatform.Application.Admin.Disputes.Notifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.Admin.Disputes.EventHandlers;

public sealed class DisputeClosedNotificationHandler(
    IDisputeClosedNotifier notifier,
    ILogger<DisputeClosedNotificationHandler> logger) : INotificationHandler<DisputeClosedNotification>
{
    public async Task Handle(DisputeClosedNotification notification, CancellationToken ct)
    {
        logger.LogInformation(
            "Dispute closed notification dispatch for dispute {DisputeId}.",
            notification.DisputeId);

        await notifier.NotifyDisputeClosedAsync(
            notification.ReporterUserId,
            notification.ReporterPartyType,
            notification.RespondentUserId,
            notification.RespondentPartyType,
            notification.DisputeId,
            notification.ResolutionNotes,
            notification.ClosedAtUtc,
            ct);
    }
}
