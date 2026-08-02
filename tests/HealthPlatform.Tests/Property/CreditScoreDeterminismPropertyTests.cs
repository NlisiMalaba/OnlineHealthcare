using FsCheck.Xunit;
using HealthPlatform.Application.Payments.CreditScoring;
using HealthPlatform.Tests.Arbitraries;

namespace HealthPlatform.Tests.Properties;

public sealed class CreditScoreDeterminismPropertyTests
{
    // Feature: online-healthcare-platform, Property 14: Credit Score Determinism
    [Property(Arbitrary = [typeof(CreditScoreDeterminismArbitraries)], MaxTest = 100)]
    public bool Same_payment_history_always_yields_the_same_credit_score(CreditScoreRequest history)
    {
        var first = CreditScoringFormula.Compute(history);
        var second = CreditScoringFormula.Compute(history);
        return first == second;
    }
}
