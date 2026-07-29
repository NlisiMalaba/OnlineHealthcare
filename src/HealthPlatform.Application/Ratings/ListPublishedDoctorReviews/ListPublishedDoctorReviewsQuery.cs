using HealthPlatform.Application.Behaviors;
using HealthPlatform.Application.Ratings;

namespace HealthPlatform.Application.Ratings.ListPublishedDoctorReviews;

public sealed record ListPublishedDoctorReviewsQuery(Guid DoctorId)
    : IQuery<IReadOnlyList<DoctorReviewDto>>;
