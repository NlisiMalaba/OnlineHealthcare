using FluentValidation.TestHelper;
using HealthPlatform.Application.Admin.Configuration.UpdatePlatformConfiguration;
using HealthPlatform.Domain.Admin;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class UpdatePlatformConfigurationCommandValidatorTests
{
    private readonly UpdatePlatformConfigurationCommandValidator _validator = new();

    [Fact]
    public void Validate_accepts_valid_configuration()
    {
        var result = _validator.TestValidate(CreateValidCommand());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_rejects_credit_threshold_outside_range()
    {
        var result = _validator.TestValidate(
            CreateValidCommand() with { CreditBalanceWarningThresholdPercent = 0 });

        result.ShouldHaveValidationErrorFor(x => x.CreditBalanceWarningThresholdPercent);
    }

    [Fact]
    public void Validate_rejects_empty_prohibited_term()
    {
        var result = _validator.TestValidate(
            CreateValidCommand() with { ProhibitedContentTerms = ["scammer", " "] });

        result.ShouldHaveValidationErrorFor("ProhibitedContentTerms[1]");
    }

    private static UpdatePlatformConfigurationCommand CreateValidCommand() =>
        new(
            Guid.CreateVersion7(),
            PlatformConfiguration.DefaultCreditBalanceWarningThresholdPercent,
            PlatformConfiguration.DefaultCreditRepaymentDueDays,
            PlatformConfiguration.DefaultInstalmentMinimumExpenseMinorUnits,
            PlatformConfiguration.DefaultInstalmentLateFeeMinorUnits,
            PlatformConfiguration.DefaultInstalmentMaxInstalments,
            PlatformConfiguration.DefaultInstalmentReminderLeadHours,
            PlatformConfiguration.DefaultInstalmentMissedPaymentGraceHours,
            PlatformConfiguration.DefaultEarlyCancellationWindowHours,
            PlatformConfiguration.DefaultLateCancellationRetentionPercentValue,
            PlatformConfiguration.DefaultProhibitedContentTerms.ToList());
}
