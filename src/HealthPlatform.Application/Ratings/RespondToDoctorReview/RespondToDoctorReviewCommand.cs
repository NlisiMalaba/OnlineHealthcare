using MediatR;

namespace HealthPlatform.Application.Ratings.RespondToDoctorReview;

public sealed record RespondToDoctorReviewCommand(Guid ReviewId, string ResponseText)
    : IRequest<DoctorReviewDto>;
