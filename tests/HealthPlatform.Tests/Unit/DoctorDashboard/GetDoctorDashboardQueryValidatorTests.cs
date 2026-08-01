using HealthPlatform.Application.DoctorDashboard.GetDoctorDashboard;
using Xunit;

namespace HealthPlatform.Tests.Unit.DoctorDashboard;

public sealed class GetDoctorDashboardQueryValidatorTests
{
    private readonly GetDoctorDashboardQueryValidator _validator = new();

    [Fact]
    public void Validate_accepts_parameterless_query()
    {
        var result = _validator.Validate(new GetDoctorDashboardQuery());

        Assert.True(result.IsValid);
    }
}
