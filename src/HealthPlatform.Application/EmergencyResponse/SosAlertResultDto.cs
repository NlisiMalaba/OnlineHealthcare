using HealthPlatform.Application.NextOfKin;

namespace HealthPlatform.Application.EmergencyResponse;

public sealed record SosAlertResultDto(
    EmergencyAlertDto Alert,
    bool EmergencyServicesDispatchAttempted,
    bool LocationAvailable,
    EmergencyHealthRecordSummaryDto HealthRecordSummary,
    IReadOnlyList<EmergencyActivePrescriptionDto> ActivePrescriptions);
