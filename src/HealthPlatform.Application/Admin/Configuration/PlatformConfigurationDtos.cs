namespace HealthPlatform.Application.Admin.Configuration;

public sealed record PlatformConfigurationDto(
    int CreditBalanceWarningThresholdPercent,
    int CreditDefaultRepaymentDueDays,
    long InstalmentMinimumExpenseMinorUnits,
    long InstalmentLateFeeMinorUnits,
    int InstalmentMaxInstalments,
    int InstalmentReminderLeadHours,
    int InstalmentMissedPaymentGraceHours,
    int EarlyCancellationWindowHours,
    decimal DefaultLateCancellationRetentionPercent,
    IReadOnlyList<string> ProhibitedContentTerms,
    Guid? UpdatedByAdminUserId,
    DateTime UpdatedAtUtc);
