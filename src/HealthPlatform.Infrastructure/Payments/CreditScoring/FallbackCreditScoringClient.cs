using HealthPlatform.Application.Payments.CreditScoring;

namespace HealthPlatform.Infrastructure.Payments.CreditScoring;

/// <summary>
/// Local/dev fallback when AiService:BaseUrl is not configured.
/// </summary>
public sealed class FallbackCreditScoringClient : ICreditScoringClient
{
    public Task<CreditScoreResult> ScoreAsync(CreditScoreRequest request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(CreditScoringFormula.Compute(request));
    }
}
