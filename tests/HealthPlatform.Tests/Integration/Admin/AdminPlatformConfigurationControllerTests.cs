using System.Security.Claims;
using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.Admin;
using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Domain.Admin;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HealthPlatform.Tests.Integration.Admin;

public sealed class AdminPlatformConfigurationControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;
    private readonly Guid _adminUserId = Guid.CreateVersion7();

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Get_returns_default_configuration_and_update_propagates_values()
    {
        var controller = CreateController();

        var getResult = await controller.GetAsync(CancellationToken.None);
        var defaults = Assert.IsType<PlatformConfigurationDto>(
            Assert.IsType<OkObjectResult>(getResult.Result).Value);

        Assert.Equal(PlatformConfiguration.DefaultCreditBalanceWarningThresholdPercent, defaults.CreditBalanceWarningThresholdPercent);
        Assert.Equal(PlatformConfiguration.DefaultEarlyCancellationWindowHours, defaults.EarlyCancellationWindowHours);
        Assert.Contains("scammer", defaults.ProhibitedContentTerms);

        var updateResult = await controller.UpdateAsync(
            new UpdatePlatformConfigurationRequest
            {
                CreditBalanceWarningThresholdPercent = 70,
                CreditDefaultRepaymentDueDays = 21,
                InstalmentMinimumExpenseMinorUnits = 15_000,
                InstalmentLateFeeMinorUnits = 800,
                InstalmentMaxInstalments = 10,
                InstalmentReminderLeadHours = 12,
                InstalmentMissedPaymentGraceHours = 36,
                EarlyCancellationWindowHours = 4,
                DefaultLateCancellationRetentionPercent = 50,
                ProhibitedContentTerms = ["scammer", "custom slur"]
            },
            CancellationToken.None);

        var updated = Assert.IsType<PlatformConfigurationDto>(
            Assert.IsType<OkObjectResult>(updateResult.Result).Value);

        Assert.Equal(70, updated.CreditBalanceWarningThresholdPercent);
        Assert.Equal(21, updated.CreditDefaultRepaymentDueDays);
        Assert.Equal(15_000, updated.InstalmentMinimumExpenseMinorUnits);
        Assert.Equal(800, updated.InstalmentLateFeeMinorUnits);
        Assert.Equal(4, updated.EarlyCancellationWindowHours);
        Assert.Equal(50, updated.DefaultLateCancellationRetentionPercent);
        Assert.Equal(["custom slur", "scammer"], updated.ProhibitedContentTerms.OrderBy(x => x).ToArray());
        Assert.Equal(_adminUserId, updated.UpdatedByAdminUserId);

        var provider = _host.GetRequiredService<IPlatformConfigurationProvider>();
        var live = await provider.GetAsync(CancellationToken.None);
        Assert.Equal(70, live.CreditBalanceWarningThresholdPercent);
        Assert.Equal(4, live.EarlyCancellationWindowHours);
        Assert.Contains("custom slur", live.ProhibitedContentTerms);
    }

    private AdminPlatformConfigurationController CreateController()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, _adminUserId.ToString()),
            new Claim(ClaimTypes.Role, "admin")
        ],
            authenticationType: "Test");

        return new AdminPlatformConfigurationController(_host.Sender)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            }
        };
    }
}
