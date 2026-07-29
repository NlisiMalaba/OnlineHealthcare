using FsCheck;
using HealthPlatform.Domain.Ratings;

namespace HealthPlatform.Tests.Arbitraries;

public sealed record DuplicateDoctorReviewCase(
    int FirstRating,
    int SecondRating,
    string? FirstReviewText,
    string? SecondReviewText);

public static class DoctorReviewArbitraries
{
    public static Arbitrary<DuplicateDoctorReviewCase> DuplicateDoctorReviewCase() =>
        (from firstRating in Gen.Choose(DoctorReviewPolicies.MinRating, DoctorReviewPolicies.MaxRating)
         from secondRating in Gen.Choose(DoctorReviewPolicies.MinRating, DoctorReviewPolicies.MaxRating)
         from firstReviewText in OptionalReviewText()
         from secondReviewText in OptionalReviewText()
         select new DuplicateDoctorReviewCase(
             firstRating,
             secondRating,
             firstReviewText,
             secondReviewText)).ToArbitrary();

    private static Gen<string?> OptionalReviewText() =>
        Gen.OneOf(
            Gen.Constant<string?>(null),
            Gen.Constant<string?>(string.Empty),
            from length in Gen.Choose(1, 120)
            from chars in Gen.ArrayOf(length, Gen.Elements(ReviewCharacters))
            select new string(chars));

    private static readonly char[] ReviewCharacters =
        "abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,!".ToCharArray();
}
