using HealthPlatform.Application.Behaviors;

namespace HealthPlatform.Application.Admin.Configuration.UpdatePlatformConfiguration;

public sealed record UpdatePlatformConfigurationCommand(
    Guid UpdatedByAdminUserId,
    int CreditBalanceWarningThresholdPercent,
    int CreditDefaultRepaymentDueDays,
    long InstalmentMinimumExpenseMinorUnits,
    long InstalmentLateFeeMinorUnits,
    int InstalmentMaxInstalments,
    int InstalmentReminderLeadHours,
    int InstalmentMissedPaymentGraceHours,
    int EarlyCancellationWindowHours,
    decimal DefaultLateCancellationRetentionPercent,
    IReadOnlyList<string> ProhibitedContentTerms) : ICommand<PlatformConfigurationDto>;
