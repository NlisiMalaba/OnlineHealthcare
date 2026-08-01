using FluentValidation;

namespace HealthPlatform.Application.Admin.LicenseVerifications.ListPendingLicenseVerifications;

public sealed class ListPendingLicenseVerificationsQueryValidator
    : AbstractValidator<ListPendingLicenseVerificationsQuery>
{
    public ListPendingLicenseVerificationsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, AdminLicenseVerificationPolicies.MaxPageSize);
    }
}
