using HealthPlatform.Domain.Ratings;

namespace HealthPlatform.Application.Ratings;

public static class DoctorReviewMappings
{
    public static DoctorReviewDto ToDto(this DoctorReview review) =>
        new(
            review.Id,
            review.AppointmentId,
            review.PatientId,
            review.DoctorId,
            review.Rating,
            review.ReviewText,
            review.Status.ToString().ToLowerInvariant(),
            review.DoctorPublicResponse,
            review.DoctorPublicResponseAtUtc,
            review.CreatedAtUtc);
}
