namespace HealthPlatform.Application.Payments.CreditScoring;

public sealed record CreditScoreRequest(
    Guid PatientId,
    int CompletedPaymentCount,
    int FailedPaymentCount,
    int MissedInstalmentCount,
    long OutstandingBalanceMinorUnits,
    long CurrentCreditLimitMinorUnits);

public sealed record CreditScoreResult(
    Guid PatientId,
    decimal CreditScore,
    long RecommendedCreditLimitMinorUnits);

public interface ICreditScoringClient
{
    Task<CreditScoreResult> ScoreAsync(CreditScoreRequest request, CancellationToken ct);
}
