using HealthPlatform.Application.EmergencyResponse;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.EmergencyResponse;

/// <summary>
/// Future-phase scaffold: logs dispatch intent without calling live emergency services.
/// </summary>
public sealed class LoggingEmergencyServicesDispatchClient(
    ILogger<LoggingEmergencyServicesDispatchClient> logger) : IEmergencyServicesDispatchClient
{
    public Task DispatchAsync(EmergencyServicesDispatchPayload payload, CancellationToken ct)
    {
        // Do not log PHI (diagnoses, medication names, allergies) — counts and ids only.
        logger.LogInformation(
            "Scaffold emergency services webhook for alert {AlertId} patient {PatientId}; " +
            "trigger={TriggerSource}; location_available={LocationAvailable}; active_prescription_count={PrescriptionCount}",
            payload.AlertId,
            payload.PatientId,
            payload.TriggerSource,
            payload.LocationAvailable,
            payload.ActivePrescriptions.Count);

        return Task.CompletedTask;
    }
}
