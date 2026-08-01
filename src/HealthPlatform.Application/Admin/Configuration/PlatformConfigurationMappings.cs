using HealthPlatform.Domain.Admin;

namespace HealthPlatform.Application.Admin.Configuration;

public static class PlatformConfigurationMappings
{
    public static PlatformConfigurationDto ToDto(this PlatformConfiguration configuration) =>
        new(
            configuration.CreditBalanceWarningThresholdPercent,
            configuration.CreditDefaultRepaymentDueDays,
            configuration.InstalmentMinimumExpenseMinorUnits,
            configuration.InstalmentLateFeeMinorUnits,
            configuration.InstalmentMaxInstalments,
            configuration.InstalmentReminderLeadHours,
            configuration.InstalmentMissedPaymentGraceHours,
            configuration.EarlyCancellationWindowHours,
            configuration.DefaultLateCancellationRetentionPercent,
            configuration.ProhibitedContentTerms.ToList(),
            configuration.UpdatedByAdminUserId,
            configuration.UpdatedAtUtc);
}
