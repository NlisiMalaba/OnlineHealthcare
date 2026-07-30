using FluentValidation.TestHelper;
using HealthPlatform.Application.Admin.Dashboard.GetAdminDashboardMetrics;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class GetAdminDashboardMetricsQueryValidatorTests
{
    private readonly GetAdminDashboardMetricsQueryValidator _validator = new();

    [Fact]
    public void Validate_accepts_null_metrics_date()
    {
        var result = _validator.TestValidate(new GetAdminDashboardMetricsQuery());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_accepts_valid_metrics_date()
    {
        var result = _validator.TestValidate(new GetAdminDashboardMetricsQuery(new DateOnly(2026, 7, 30)));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_rejects_metrics_date_before_year_2000()
    {
        var result = _validator.TestValidate(new GetAdminDashboardMetricsQuery(new DateOnly(1999, 12, 31)));

        result.ShouldHaveValidationErrorFor(x => x.MetricsDate);
    }
}
