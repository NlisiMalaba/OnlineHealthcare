using FluentValidation.TestHelper;
using HealthPlatform.Application.Admin.LicenseVerifications;
using HealthPlatform.Application.Admin.LicenseVerifications.ListPendingLicenseVerifications;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class ListPendingLicenseVerificationsQueryValidatorTests
{
    private readonly ListPendingLicenseVerificationsQueryValidator _validator = new();

    [Fact]
    public void Validate_accepts_default_pagination()
    {
        var result = _validator.TestValidate(new ListPendingLicenseVerificationsQuery());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_rejects_page_below_one()
    {
        var result = _validator.TestValidate(new ListPendingLicenseVerificationsQuery(Page: 0));

        result.ShouldHaveValidationErrorFor(x => x.Page);
    }

    [Fact]
    public void Validate_rejects_page_size_above_max()
    {
        var result = _validator.TestValidate(
            new ListPendingLicenseVerificationsQuery(PageSize: AdminLicenseVerificationPolicies.MaxPageSize + 1));

        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }
}
