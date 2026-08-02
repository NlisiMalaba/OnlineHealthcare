namespace HealthPlatform.Domain.Payments.CreditLine;

public static class CreditLinePolicies
{
    public const int BalanceWarningThresholdPercent = 80;

    public const int DefaultRepaymentDueDays = 30;

    public const int MinCreditScore = 300;

    public const int MaxCreditScore = 850;

    public const long MinCreditLimitMinorUnits = 5_000;

    public const long MaxCreditLimitMinorUnits = 50_000;

    public const long DefaultNewLineLimitMinorUnits = 10_000;

    public const decimal DefaultNewLineScore = 500m;

    public static bool ShouldEmitBalanceWarning(
        long outstandingBalanceMinorUnits,
        long creditLimitMinorUnits,
        int balanceWarningThresholdPercent = BalanceWarningThresholdPercent) =>
        creditLimitMinorUnits > 0
        && balanceWarningThresholdPercent > 0
        && outstandingBalanceMinorUnits * 100 > creditLimitMinorUnits * balanceWarningThresholdPercent;

    public static bool HasAvailableCredit(
        long outstandingBalanceMinorUnits,
        long creditLimitMinorUnits,
        long chargeAmountMinorUnits) =>
        creditLimitMinorUnits > 0
        && chargeAmountMinorUnits > 0
        && outstandingBalanceMinorUnits + chargeAmountMinorUnits <= creditLimitMinorUnits;

    public static decimal ClampScore(decimal score) =>
        Math.Clamp(score, MinCreditScore, MaxCreditScore);

    public static long ClampLimit(long limitMinorUnits) =>
        Math.Clamp(limitMinorUnits, MinCreditLimitMinorUnits, MaxCreditLimitMinorUnits);
}
