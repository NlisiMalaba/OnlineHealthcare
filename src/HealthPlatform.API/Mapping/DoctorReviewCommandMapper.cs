using HealthPlatform.API.Requests.Ratings;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;

namespace HealthPlatform.API.Mapping;

public static class DoctorReviewCommandMapper
{
    public static SubmitDoctorReviewCommand ToSubmitCommand(
        Guid appointmentId,
        SubmitDoctorReviewRequest request) =>
        new(appointmentId, request.Rating, request.ReviewText);
}
