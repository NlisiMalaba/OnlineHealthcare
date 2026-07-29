using FluentValidation;
using HealthPlatform.Domain.Ratings;

namespace HealthPlatform.Application.Ratings.SubmitDoctorReview;

public sealed class SubmitDoctorReviewCommandValidator : AbstractValidator<SubmitDoctorReviewCommand>
{
    public SubmitDoctorReviewCommandValidator()
    {
        RuleFor(x => x.AppointmentId)
            .NotEmpty();

        RuleFor(x => x.Rating)
            .InclusiveBetween(DoctorReviewPolicies.MinRating, DoctorReviewPolicies.MaxRating);

        RuleFor(x => x.ReviewText)
            .MaximumLength(DoctorReviewPolicies.MaxReviewTextLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ReviewText));
    }
}
