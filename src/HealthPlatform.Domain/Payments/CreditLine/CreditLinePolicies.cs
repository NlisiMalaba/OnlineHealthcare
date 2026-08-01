namespace HealthPlatform.Domain.Payments.CreditLine;

public static class CreditLinePolicies
{
    public const int BalanceWarningThresholdPercent = 80;

    public const int DefaultRepaymentDueDays = 30;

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
}
