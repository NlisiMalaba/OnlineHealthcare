using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Ratings.Events;

public sealed record DoctorReviewSubmittedDomainEvent(
    Guid ReviewId,
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    int Rating,
    DateTime SubmittedAtUtc) : DomainEvent;
