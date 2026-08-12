namespace HealthPlatform.Application.Identity;

public static class IdentityErrorCodes
{
    public const string IdentityConflict = "IDENTITY_CONFLICT";
    public const string InvalidSocialToken = "INVALID_SOCIAL_TOKEN";
    public const string LicenseInvalid = "LICENSE_INVALID";
    public const string DoctorNotFound = "DOCTOR_NOT_FOUND";
    public const string InvalidVerificationState = "INVALID_VERIFICATION_STATE";
    public const string PharmacyNotFound = "PHARMACY_NOT_FOUND";
    public const string LabPartnerNotFound = "LAB_PARTNER_NOT_FOUND";
    public const string PatientNotFound = "PATIENT_NOT_FOUND";
    public const string PatientAlreadyErased = "PATIENT_ALREADY_ERASED";
    public const string PatientErasureBlockedByRetention = "PATIENT_ERASURE_BLOCKED_BY_RETENTION";
}
