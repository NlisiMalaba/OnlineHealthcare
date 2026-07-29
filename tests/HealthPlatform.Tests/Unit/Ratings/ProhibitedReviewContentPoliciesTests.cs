using HealthPlatform.Domain.Ratings;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

public sealed class ProhibitedReviewContentPoliciesTests
{
    [Theory]
    [InlineData("This doctor is a scammer")]
    [InlineData("Please go die somewhere else")]
    [InlineData("They have a fake license")]
    public void ContainsProhibitedContent_returns_true_for_prohibited_terms(string input)
    {
        Assert.True(ProhibitedReviewContentPolicies.ContainsProhibitedContent(input));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Excellent bedside manner")]
    [InlineData("Very professional consultation")]
    public void ContainsProhibitedContent_returns_false_for_clean_input(string? input)
    {
        Assert.False(ProhibitedReviewContentPolicies.ContainsProhibitedContent(input));
    }
}
