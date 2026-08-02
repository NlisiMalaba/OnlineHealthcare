using HealthPlatform.Application.Payments.CreditScoring;
using HealthPlatform.Domain.Payments.CreditLine;
using HealthPlatform.Domain.Payments.CreditLine.Events;
using Xunit;

namespace HealthPlatform.Tests.Unit.Payments.CreditScoring;

public sealed class CreditScoringFormulaTests
{
    [Fact]
    public void Empty_history_returns_baseline_score_and_limit()
    {
        // Task 31.8: credit score with no payment history
        var result = CreditScoringFormula.Compute(new CreditScoreRequest(
            Guid.CreateVersion7(),
            0,
            0,
            0,
            0,
            0));

        Assert.Equal(500, result.CreditScore);
        Assert.Equal(18_182, result.RecommendedCreditLimitMinorUnits);
    }

    [Fact]
    public void Strong_history_increases_score()
    {
        var result = CreditScoringFormula.Compute(new CreditScoreRequest(
            Guid.CreateVersion7(),
            CompletedPaymentCount: 20,
            0,
            0,
            0,
            0));

        Assert.Equal(650, result.CreditScore);
        Assert.Equal(31_818, result.RecommendedCreditLimitMinorUnits);
    }

    [Fact]
    public void Same_input_produces_same_output()
    {
        var request = new CreditScoreRequest(Guid.CreateVersion7(), 3, 1, 0, 0, 0);
        var first = CreditScoringFormula.Compute(request);
        var second = CreditScoringFormula.Compute(request);
        Assert.Equal(first, second);
    }
}

public sealed class PatientCreditLineApplyScoreAndLimitTests
{
    [Fact]
    public void ApplyScoreAndLimit_raises_event_when_limit_changes()
    {
        var line = PatientCreditLine.Open(Guid.CreateVersion7(), 10_000, 500m, "USD");
        var changedAt = DateTime.UtcNow;

        var result = line.ApplyScoreAndLimit(650m, 20_000, changedAt);

        Assert.True(result.LimitChanged);
        Assert.Equal(10_000, result.PreviousCreditLimitMinorUnits);
        Assert.Equal(20_000, result.NewCreditLimitMinorUnits);
        Assert.Equal(650m, line.CreditScore);
        Assert.Contains(line.DomainEvents, e => e is CreditLimitChangedDomainEvent);
    }

    [Fact]
    public void ApplyScoreAndLimit_does_not_raise_event_when_unchanged()
    {
        var line = PatientCreditLine.Open(Guid.CreateVersion7(), 10_000, 500m, "USD");

        var result = line.ApplyScoreAndLimit(500m, 10_000, DateTime.UtcNow);

        Assert.False(result.LimitChanged);
        Assert.Empty(line.DomainEvents);
    }
}
