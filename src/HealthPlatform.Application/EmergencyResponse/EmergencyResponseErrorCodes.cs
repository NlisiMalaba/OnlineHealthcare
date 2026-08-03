namespace HealthPlatform.Application.EmergencyResponse;

public static class EmergencyResponseErrorCodes
{
    public const string PatientNotFound = "PATIENT_NOT_FOUND";

    public const string AlertNotFound = "EMERGENCY_ALERT_NOT_FOUND";

    public const string AlertAlreadyResolved = "EMERGENCY_ALERT_ALREADY_RESOLVED";

    public const string InvalidLocation = "EMERGENCY_INVALID_LOCATION";
}
