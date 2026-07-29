namespace HealthPlatform.Application.SecondOpinions;

public static class SecondOpinionErrorCodes
{
    public const string PatientNotFound = "PATIENT_NOT_FOUND";
    public const string DoctorNotFound = "DOCTOR_NOT_FOUND";
    public const string DoctorNotVerified = "DOCTOR_NOT_VERIFIED";
    public const string HealthRecordNotFound = "HEALTH_RECORD_NOT_FOUND";
    public const string SecondOpinionNotFound = "SECOND_OPINION_NOT_FOUND";
    public const string PendingSecondOpinionExists = "PENDING_SECOND_OPINION_EXISTS";
    public const string HealthRecordAccessAlreadyGranted = "HEALTH_RECORD_ACCESS_ALREADY_GRANTED";
    public const string SecondOpinionAccessDenied = "SECOND_OPINION_ACCESS_DENIED";
    public const string SecondOpinionResponseNotAllowed = "SECOND_OPINION_RESPONSE_NOT_ALLOWED";
    public const string SecondOpinionRestricted = "SECOND_OPINION_RESTRICTED";
}
