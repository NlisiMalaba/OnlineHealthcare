using HealthPlatform.Domain.Events;
using HealthPlatform.Domain.Ratings;

namespace HealthPlatform.Domain.Ratings.Events;

public sealed record DoctorReviewSubmittedDomainEvent(
    Guid ReviewId,
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    int Rating,
    DoctorReviewStatus Status,
    DateTime SubmittedAtUtc) : DomainEvent;
