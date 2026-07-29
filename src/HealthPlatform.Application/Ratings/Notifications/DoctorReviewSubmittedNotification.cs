using HealthPlatform.Domain.Ratings;
using MediatR;

namespace HealthPlatform.Application.Ratings.Notifications;

public sealed record DoctorReviewSubmittedNotification(
    Guid ReviewId,
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    int Rating,
    DoctorReviewStatus Status,
    DateTime SubmittedAtUtc,
    DateTime OccurredAtUtc) : INotification;
