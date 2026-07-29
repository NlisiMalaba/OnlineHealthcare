using FsCheck;
using HealthPlatform.Domain.Ratings;

namespace HealthPlatform.Tests.Arbitraries;

public enum DoctorReviewModerationExpectation
{
    Flagged = 0,
    Published = 1
}

public sealed record ProhibitedContentFlaggingCase(
    int Rating,
    string? ReviewText,
    DoctorReviewModerationExpectation Expectation);

public static class ProhibitedReviewContentArbitraries
{
    public static Arbitrary<ProhibitedContentFlaggingCase> ProhibitedContentFlaggingCase() =>
        Gen.OneOf(FlaggedCase(), PublishedCase()).ToArbitrary();

    private static Gen<ProhibitedContentFlaggingCase> FlaggedCase() =>
        from term in Gen.Elements(ProhibitedReviewContentPolicies.Terms)
        from prefix in Gen.Elements("", "I think ", "Honestly, ", "This doctor is a ")
        from suffix in Gen.Elements("", ".", " and unprofessional.")
        from rating in Gen.Choose(DoctorReviewPolicies.MinRating, DoctorReviewPolicies.MaxRating)
        select new ProhibitedContentFlaggingCase(
            rating,
            $"{prefix}{term}{suffix}",
            DoctorReviewModerationExpectation.Flagged);

    private static Gen<ProhibitedContentFlaggingCase> PublishedCase() =>
        from rating in Gen.Choose(DoctorReviewPolicies.MinRating, DoctorReviewPolicies.MaxRating)
        from reviewText in Gen.OneOf(
            Gen.Constant<string?>(null),
            Gen.Constant<string?>(string.Empty),
            Gen.Constant<string?>("Excellent bedside manner."),
            Gen.Constant<string?>("Very professional consultation."),
            Gen.Constant<string?>("Helpful and attentive throughout."))
        select new ProhibitedContentFlaggingCase(
            rating,
            reviewText,
            DoctorReviewModerationExpectation.Published);
}
