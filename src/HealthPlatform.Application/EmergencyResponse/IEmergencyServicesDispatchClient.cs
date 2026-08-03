namespace HealthPlatform.Application.EmergencyResponse;

public sealed record EmergencyActivePrescriptionDto(
    Guid PrescriptionId,
    string MedicationName,
    string Dosage,
    string Frequency,
    DateTime ExpiresAtUtc);

public sealed record EmergencyHealthRecordSummaryDto(
    Guid? HealthRecordId,
    string? BloodType,
    IReadOnlyList<string> KnownAllergies,
    IReadOnlyList<string> ChronicConditions,
    int VisibleEntryCount);

public sealed record EmergencyServicesDispatchPayload(
    Guid AlertId,
    Guid PatientId,
    string TriggerSource,
    string TriggerReason,
    DateTime TriggeredAtUtc,
    double? Latitude,
    double? Longitude,
    bool LocationAvailable,
    EmergencyHealthRecordSummaryDto HealthRecordSummary,
    IReadOnlyList<EmergencyActivePrescriptionDto> ActivePrescriptions);

public interface IEmergencyServicesDispatchClient
{
    /// <summary>
    /// Future-phase scaffold: outbound webhook to local emergency dispatch.
    /// Implementations must not call live PSAPs until configured for production.
    /// </summary>
    Task DispatchAsync(EmergencyServicesDispatchPayload payload, CancellationToken ct);
}
