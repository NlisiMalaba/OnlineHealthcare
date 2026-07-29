using FluentValidation;
using HealthPlatform.Domain.Ratings;

namespace HealthPlatform.Application.Ratings.RespondToDoctorReview;

public sealed class RespondToDoctorReviewCommandValidator : AbstractValidator<RespondToDoctorReviewCommand>
{
    public RespondToDoctorReviewCommandValidator()
    {
        RuleFor(x => x.ReviewId)
            .NotEmpty();

        RuleFor(x => x.ResponseText)
            .NotEmpty()
            .MaximumLength(DoctorReviewPolicies.MaxPublicResponseLength);
    }
}
