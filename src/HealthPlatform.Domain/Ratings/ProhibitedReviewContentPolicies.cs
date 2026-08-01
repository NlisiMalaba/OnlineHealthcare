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

    public static bool ContainsProhibitedContent(string? reviewText) =>
        ContainsProhibitedContent(reviewText, Terms);

    public static bool ContainsProhibitedContent(string? reviewText, IEnumerable<string> terms)
    {
        if (string.IsNullOrWhiteSpace(reviewText))
        {
            return false;
        }

        var normalized = reviewText.Trim().ToLowerInvariant();
        return terms.Any(term =>
            !string.IsNullOrWhiteSpace(term)
            && normalized.Contains(term.Trim().ToLowerInvariant(), StringComparison.Ordinal));
    }
}
