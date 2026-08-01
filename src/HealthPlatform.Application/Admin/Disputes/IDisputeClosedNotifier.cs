namespace HealthPlatform.Application.Admin.Disputes;

public interface IDisputeClosedNotifier
{
    Task NotifyDisputeClosedAsync(
        Guid reporterUserId,
        string reporterPartyType,
        Guid respondentUserId,
        string respondentPartyType,
        Guid disputeId,
        string? resolutionNotes,
        DateTime closedAtUtc,
        CancellationToken ct);
}
