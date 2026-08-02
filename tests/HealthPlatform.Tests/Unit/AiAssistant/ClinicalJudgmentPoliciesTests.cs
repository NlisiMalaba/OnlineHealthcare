using HealthPlatform.Application.AiAssistant;
using Xunit;

namespace HealthPlatform.Tests.Unit.AiAssistant;

public sealed class ClinicalJudgmentPoliciesTests
{
    [Theory]
    [InlineData("Can you diagnose my rash?")]
    [InlineData("What dosage should I take?")]
    [InlineData("Is it safe to stop my medication?")]
    public void Clinical_questions_require_judgment(string question)
    {
        Assert.True(ClinicalJudgmentPolicies.RequiresClinicalJudgment(question));
    }

    [Theory]
    [InlineData("How do I book an appointment?")]
    [InlineData("Where are notification settings?")]
    [InlineData("")]
    [InlineData(null)]
    public void Non_clinical_questions_do_not_require_judgment(string? question)
    {
        Assert.False(ClinicalJudgmentPolicies.RequiresClinicalJudgment(question));
    }
}
