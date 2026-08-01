using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Application.Notifications;
using HealthPlatform.Infrastructure.Notifications.Routing;

namespace HealthPlatform.Infrastructure.Notifications.Routing;

public sealed class RoutingDisputeClosedNotifier(INotificationDispatcher dispatcher)
    : IDisputeClosedNotifier
{
    public async Task NotifyDisputeClosedAsync(
        Guid reporterUserId,
        string reporterPartyType,
        Guid respondentUserId,
        string respondentPartyType,
        Guid disputeId,
        string? resolutionNotes,
        DateTime closedAtUtc,
        CancellationToken ct)
    {
        var data = new Dictionary<string, string>
        {
            ["dispute_id"] = disputeId.ToString(),
            ["closed_at_utc"] = closedAtUtc.ToString("O")
        };

        if (!string.IsNullOrWhiteSpace(resolutionNotes))
        {
            data["has_resolution_notes"] = "true";
        }

        await NotificationRoutingSupport.DispatchToUserAsync(
            dispatcher,
            reporterUserId,
            MapPartyType(reporterPartyType),
            NotificationEventTypes.DisputeClosed,
            NotificationCriticality.Standard,
            "Dispute closed",
            "A dispute you reported has been closed by an administrator.",
            data,
            ct);

        await NotificationRoutingSupport.DispatchToUserAsync(
            dispatcher,
            respondentUserId,
            MapPartyType(respondentPartyType),
            NotificationEventTypes.DisputeClosed,
            NotificationCriticality.Standard,
            "Dispute closed",
            "A dispute involving you has been closed by an administrator.",
            data,
            ct);
    }

    private static NotificationRecipientType MapPartyType(string partyType) =>
        partyType.Trim().ToLowerInvariant() switch
        {
            "patient" => NotificationRecipientType.Patient,
            "doctor" => NotificationRecipientType.Doctor,
            "pharmacy" => NotificationRecipientType.Pharmacy,
            _ => NotificationRecipientType.Patient
        };
}
