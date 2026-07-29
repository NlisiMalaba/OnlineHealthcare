namespace HealthPlatform.Domain.Ratings;

public static class ProhibitedReviewContentPolicies
{
    public static readonly string[] Terms =
    [
        "scammer",
        "fraudster",
        "kill him",
        "kill her",
        "hate speech",
        "racial slur",
        "go die",
        "worthless quack",
        "fake license",
        "bribe me"
    ];

    public static bool ContainsProhibitedContent(string? reviewText)
    {
        if (string.IsNullOrWhiteSpace(reviewText))
        {
            return false;
        }

        var normalized = reviewText.Trim().ToLowerInvariant();
        return Terms.Any(term => normalized.Contains(term, StringComparison.Ordinal));
    }
}
