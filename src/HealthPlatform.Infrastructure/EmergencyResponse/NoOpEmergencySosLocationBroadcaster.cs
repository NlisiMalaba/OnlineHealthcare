using HealthPlatform.Application.EmergencyResponse;

namespace HealthPlatform.Infrastructure.EmergencyResponse;

/// <summary>
/// No-op broadcaster used when SignalR is not wired (e.g. unit test host).
/// </summary>
public sealed class NoOpEmergencySosLocationBroadcaster : IEmergencySosLocationBroadcaster
{
    public Task BroadcastLocationAsync(
        Guid alertId,
        Guid patientId,
        double latitude,
        double longitude,
        DateTime recordedAtUtc,
        CancellationToken ct) =>
        Task.CompletedTask;
}
