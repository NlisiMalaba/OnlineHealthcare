namespace HealthPlatform.Application.Ratings;

public sealed record DoctorReviewDto(
    Guid Id,
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    int Rating,
    string? ReviewText,
    string Status,
    string? DoctorPublicResponse,
    DateTime? DoctorPublicResponseAtUtc,
    DateTime CreatedAtUtc);
