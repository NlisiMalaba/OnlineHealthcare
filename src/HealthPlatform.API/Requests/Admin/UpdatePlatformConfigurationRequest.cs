namespace HealthPlatform.API.Requests.Admin;

public sealed class UpdatePlatformConfigurationRequest
{
    public int CreditBalanceWarningThresholdPercent { get; init; }

    public int CreditDefaultRepaymentDueDays { get; init; }

    public long InstalmentMinimumExpenseMinorUnits { get; init; }

    public long InstalmentLateFeeMinorUnits { get; init; }

    public int InstalmentMaxInstalments { get; init; }

    public int InstalmentReminderLeadHours { get; init; }

    public int InstalmentMissedPaymentGraceHours { get; init; }

    public int EarlyCancellationWindowHours { get; init; }

    public decimal DefaultLateCancellationRetentionPercent { get; init; }

    public required IReadOnlyList<string> ProhibitedContentTerms { get; init; }
}
