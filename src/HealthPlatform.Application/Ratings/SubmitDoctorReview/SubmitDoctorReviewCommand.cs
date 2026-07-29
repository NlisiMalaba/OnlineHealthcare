using HealthPlatform.Application.Behaviors;
using HealthPlatform.Application.Ratings;

namespace HealthPlatform.Application.Ratings.SubmitDoctorReview;

public sealed record SubmitDoctorReviewCommand(
    Guid AppointmentId,
    int Rating,
    string? ReviewText) : ICommand<DoctorReviewDto>;
