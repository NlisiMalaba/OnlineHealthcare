namespace HealthPlatform.Application.EmergencyResponse;

public static class EmergencySosGroupNames
{
    public static string ForAlert(Guid alertId) => $"emergency-sos:{alertId:N}";
}

public static class EmergencySosHubEvents
{
    public const string LocationUpdated = "emergencySosLocationUpdated";
}

public sealed record EmergencySosLocationUpdatedDto(
    Guid AlertId,
    Guid PatientId,
    double Latitude,
    double Longitude,
    DateTime RecordedAtUtc);
