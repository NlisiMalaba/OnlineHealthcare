namespace HealthPlatform.Application.Payments.CreditScoring;

/// <summary>
/// Pure deterministic credit scoring (mirrors HealthPlatform.AI credit_scoring.scoring).
/// </summary>
public static class CreditScoringFormula
{
    public const int MinScore = 300;
    public const int MaxScore = 850;
    public const int BaseScore = 500;
    public const int CompletedPaymentBonus = 15;
    public const int CompletedPaymentBonusCap = 150;
    public const int FailedPaymentPenalty = 40;
    public const int FailedPaymentPenaltyCap = 200;
    public const int MissedInstalmentPenalty = 50;
    public const int MissedInstalmentPenaltyCap = 200;
    public const int OutstandingRatioPenaltyCap = 100;
    public const long MinLimitMinorUnits = 5_000;
    public const long MaxLimitMinorUnits = 50_000;

    public static CreditScoreResult Compute(CreditScoreRequest request)
    {
        var completedBonus = Math.Min(
            request.CompletedPaymentCount * CompletedPaymentBonus,
            CompletedPaymentBonusCap);
        var failedPenalty = Math.Min(
            request.FailedPaymentCount * FailedPaymentPenalty,
            FailedPaymentPenaltyCap);
        var missedPenalty = Math.Min(
            request.MissedInstalmentCount * MissedInstalmentPenalty,
            MissedInstalmentPenaltyCap);

        var outstandingPenalty = 0;
        if (request.CurrentCreditLimitMinorUnits > 0)
        {
            var ratio = (double)request.OutstandingBalanceMinorUnits / request.CurrentCreditLimitMinorUnits;
            outstandingPenalty = Math.Min((int)Math.Floor(ratio * 100), OutstandingRatioPenaltyCap);
        }

        var raw = BaseScore + completedBonus - failedPenalty - missedPenalty - outstandingPenalty;
        var score = Math.Clamp(raw, MinScore, MaxScore);
        var limit = LimitFromScore(score);

        return new CreditScoreResult(request.PatientId, score, limit);
    }

    public static long LimitFromScore(int score)
    {
        var span = MaxScore - MinScore;
        var scaled = (long)Math.Round((score - MinScore) / (double)span * MaxLimitMinorUnits);
        return Math.Clamp(scaled, MinLimitMinorUnits, MaxLimitMinorUnits);
    }
}
