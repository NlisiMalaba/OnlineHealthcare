namespace HealthPlatform.Application.Audit;

public static class AuditActions
{
    public const string HealthRecordAccessGranted = "health_record_access_granted";

    public const string HealthRecordAccessRevoked = "health_record_access_revoked";

    public const string HealthRecordAccessDenied = "health_record_access_denied";

    public const string HealthRecordAccessed = "health_record_accessed";

    public const string SecondOpinionRestrictionViolation = "second_opinion_restriction_violation";

    public const string EmergencySosTriggered = "emergency_sos_triggered";

    public const string EmergencyAlertResolved = "emergency_alert_resolved";

    public const string PatientAccountErasureRequested = "patient_account_erasure_requested";
}
