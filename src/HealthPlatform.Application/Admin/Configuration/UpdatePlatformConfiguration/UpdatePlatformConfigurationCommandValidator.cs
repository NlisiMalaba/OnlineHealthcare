using FluentValidation;
using HealthPlatform.Domain.Admin;

namespace HealthPlatform.Application.Admin.Configuration.UpdatePlatformConfiguration;

public sealed class UpdatePlatformConfigurationCommandValidator
    : AbstractValidator<UpdatePlatformConfigurationCommand>
{
    public UpdatePlatformConfigurationCommandValidator()
    {
        RuleFor(x => x.UpdatedByAdminUserId).NotEmpty();
        RuleFor(x => x.CreditBalanceWarningThresholdPercent).InclusiveBetween(1, 100);
        RuleFor(x => x.CreditDefaultRepaymentDueDays).InclusiveBetween(1, 365);
        RuleFor(x => x.InstalmentMinimumExpenseMinorUnits).GreaterThan(0);
        RuleFor(x => x.InstalmentLateFeeMinorUnits).GreaterThanOrEqualTo(0);
        RuleFor(x => x.InstalmentMaxInstalments).InclusiveBetween(1, 60);
        RuleFor(x => x.InstalmentReminderLeadHours).InclusiveBetween(1, 168);
        RuleFor(x => x.InstalmentMissedPaymentGraceHours).InclusiveBetween(0, 168);
        RuleFor(x => x.EarlyCancellationWindowHours).InclusiveBetween(0, 168);
        RuleFor(x => x.DefaultLateCancellationRetentionPercent).InclusiveBetween(0, 100);
        RuleFor(x => x.ProhibitedContentTerms).NotNull();
        RuleFor(x => x.ProhibitedContentTerms)
            .Must(terms => terms.Count <= PlatformConfiguration.MaxProhibitedTerms)
            .WithMessage($"Prohibited content terms cannot exceed {PlatformConfiguration.MaxProhibitedTerms} entries.");
        RuleForEach(x => x.ProhibitedContentTerms)
            .NotEmpty()
            .MaximumLength(PlatformConfiguration.MaxProhibitedTermLength);
    }
}
