using FluentValidation;

namespace HealthPlatform.Application.Ratings.ListPublishedDoctorReviews;

public sealed class ListPublishedDoctorReviewsQueryValidator
    : AbstractValidator<ListPublishedDoctorReviewsQuery>
{
    public ListPublishedDoctorReviewsQueryValidator()
    {
        RuleFor(x => x.DoctorId)
            .NotEmpty();
    }
}
