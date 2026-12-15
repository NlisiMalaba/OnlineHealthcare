using HealthPlatform.API.Controllers;
using HealthPlatform.Application.Admin.Accounts;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Admin;

public sealed class AdminAccountsControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task List_and_get_return_doctor_accounts()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var controller = new AdminAccountsController(_host.Sender);

        var listResult = await controller.ListAsync(null, null, false, 1, 20, CancellationToken.None);
        var listOk = Assert.IsType<OkObjectResult>(listResult.Result);
        var list = Assert.IsType<AdminAccountListDto>(listOk.Value);
        Assert.True(list.TotalCount >= 1);
        Assert.Contains(list.Items, item => item.AccountId == doctorRegistration.DoctorId);

        var getResult = await controller.GetAsync("doctors", doctorRegistration.DoctorId, CancellationToken.None);
        var getOk = Assert.IsType<OkObjectResult>(getResult.Result);
        var doctor = Assert.IsType<AdminAccountDto>(getOk.Value);
        Assert.Equal(AdminAccountType.Doctor, doctor.AccountType);
        Assert.Equal("pending", doctor.Status);
    }

    [Fact]
    public async Task Approve_suspend_and_deactivate_doctor_account()
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        var controller = new AdminAccountsController(_host.Sender);

        var approveResult = await controller.ApproveAsync("doctors", registration.DoctorId, CancellationToken.None);
        var approved = Assert.IsType<AdminAccountDto>(Assert.IsType<OkObjectResult>(approveResult.Result).Value);
        Assert.Equal("verified", approved.Status);

        var suspendResult = await controller.SuspendAsync("doctors", registration.DoctorId, CancellationToken.None);
        var suspended = Assert.IsType<AdminAccountDto>(Assert.IsType<OkObjectResult>(suspendResult.Result).Value);
        Assert.Equal("suspended", suspended.Status);

        var reapproveResult = await controller.ApproveAsync("doctors", registration.DoctorId, CancellationToken.None);
        var reapproved = Assert.IsType<AdminAccountDto>(Assert.IsType<OkObjectResult>(reapproveResult.Result).Value);
        Assert.Equal("verified", reapproved.Status);

        var deactivateResult = await controller.DeactivateAsync("doctors", registration.DoctorId, CancellationToken.None);
        var deactivated = Assert.IsType<AdminAccountDto>(Assert.IsType<OkObjectResult>(deactivateResult.Result).Value);
        Assert.Equal("deactivated", deactivated.Status);
        Assert.True(deactivated.IsDeactivated);

        var doctor = await _host.DbContext.Doctors
            .IgnoreQueryFilters()
            .SingleAsync(d => d.Id == registration.DoctorId);
        Assert.True(doctor.IsDeleted);
        Assert.NotNull(doctor.DeletedAt);
    }
}
