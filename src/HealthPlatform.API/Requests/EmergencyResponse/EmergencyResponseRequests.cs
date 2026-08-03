namespace HealthPlatform.API.Requests.EmergencyResponse;

public sealed record TriggerManualSosRequest(
    double? Latitude,
    double? Longitude,
    string? TriggerReason);

public sealed record UpdateSosLocationRequest(
    double Latitude,
    double Longitude);

public sealed record ResolveEmergencyAlertRequest(
    string RespondingParty,
    string Outcome);

public sealed record HandleIotCollapseDetectionRequest(
    Guid PatientId,
    string TriggerReason,
    string? BiometricReadingType,
    double? ReadingValue,
    double? Latitude,
    double? Longitude);
