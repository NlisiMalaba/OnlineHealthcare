namespace HealthPlatform.Application.EmergencyResponse;

/// <summary>
/// Scaffold for real-time GPS broadcast to next-of-kin during an active SOS (SignalR).
/// </summary>
public interface IEmergencySosLocationBroadcaster
{
    Task BroadcastLocationAsync(
        Guid alertId,
        Guid patientId,
        double latitude,
        double longitude,
        DateTime recordedAtUtc,
        CancellationToken ct);
}
