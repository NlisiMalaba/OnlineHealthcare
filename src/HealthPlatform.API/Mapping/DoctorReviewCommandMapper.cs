using HealthPlatform.API.Requests.Ratings;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Application.Ratings.RespondToDoctorReview;

namespace HealthPlatform.API.Mapping;

public static class DoctorReviewCommandMapper
{
    public static SubmitDoctorReviewCommand ToSubmitCommand(
        Guid appointmentId,
        SubmitDoctorReviewRequest request) =>
        new(appointmentId, request.Rating, request.ReviewText);

    public static RespondToDoctorReviewCommand ToRespondCommand(
        Guid reviewId,
        RespondToDoctorReviewRequest request) =>
        new(reviewId, request.ResponseText);
}
