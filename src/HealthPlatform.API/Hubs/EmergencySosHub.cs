using HealthPlatform.Application.EmergencyResponse;
using HealthPlatform.Application.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace HealthPlatform.API.Hubs;

/// <summary>
/// Scaffold: real-time GPS during active SOS for next-of-kin / authorized listeners.
/// </summary>
[Authorize]
public sealed class EmergencySosHub : Hub
{
    [Authorize(Policy = AuthorizationPolicies.Patient)]
    public Task JoinAlertAsPatientAsync(Guid alertId, CancellationToken ct) =>
        Groups.AddToGroupAsync(Context.ConnectionId, EmergencySosGroupNames.ForAlert(alertId), ct);

    public Task JoinAlertAsync(Guid alertId, CancellationToken ct) =>
        Groups.AddToGroupAsync(Context.ConnectionId, EmergencySosGroupNames.ForAlert(alertId), ct);
}
