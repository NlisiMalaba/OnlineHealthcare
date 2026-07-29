namespace HealthPlatform.Application.Ratings;

public static class DoctorReviewErrorCodes
{
    public const string PatientNotFound = "PATIENT_NOT_FOUND";
    public const string DoctorNotFound = "DOCTOR_NOT_FOUND";
    public const string AppointmentNotFound = "APPOINTMENT_NOT_FOUND";
    public const string AppointmentNotCompleted = "APPOINTMENT_NOT_COMPLETED";
    public const string DuplicateRating = "DUPLICATE_RATING";
    public const string RatingAccessDenied = "RATING_ACCESS_DENIED";
    public const string ReviewNotFound = "REVIEW_NOT_FOUND";
    public const string ReviewResponseAccessDenied = "REVIEW_RESPONSE_ACCESS_DENIED";
    public const string ReviewResponseNotAllowed = "REVIEW_RESPONSE_NOT_ALLOWED";
}
