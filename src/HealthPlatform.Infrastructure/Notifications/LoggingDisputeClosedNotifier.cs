using HealthPlatform.Application.Admin.Disputes;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Notifications;

public sealed class LoggingDisputeClosedNotifier(ILogger<LoggingDisputeClosedNotifier> logger)
    : IDisputeClosedNotifier
{
    public Task NotifyDisputeClosedAsync(
        Guid reporterUserId,
        string reporterPartyType,
        Guid respondentUserId,
        string respondentPartyType,
        Guid disputeId,
        string? resolutionNotes,
        DateTime closedAtUtc,
        CancellationToken ct)
    {
        logger.LogInformation(
            "Dispute closed notification requested for dispute {DisputeId} to reporter {ReporterUserId} and respondent {RespondentUserId}.",
            disputeId,
            reporterUserId,
            respondentUserId);
        return Task.CompletedTask;
    }
}
