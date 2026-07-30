using HealthPlatform.API.Controllers;
using HealthPlatform.Application.Admin.Accounts;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.ValueObjects;
using HealthPlatform.Infrastructure.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Identity;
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
    public async Task List_and_get_return_doctor_pharmacy_and_lab_partner_accounts()
    {
        var doctorRegistration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        var pharmacyRegistration = await _host.Sender.Send(
            PharmacyRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        var labPartner = await SeedLabPartnerAsync();

        var controller = new AdminAccountsController(_host.Sender);

        var listResult = await controller.ListAsync(null, null, false, 1, 20, CancellationToken.None);
        var listOk = Assert.IsType<OkObjectResult>(listResult.Result);
        var list = Assert.IsType<AdminAccountListDto>(listOk.Value);
        Assert.True(list.TotalCount >= 3);
        Assert.Contains(list.Items, item => item.AccountId == doctorRegistration.DoctorId);
        Assert.Contains(list.Items, item => item.AccountId == pharmacyRegistration.PharmacyId);
        Assert.Contains(list.Items, item => item.AccountId == labPartner.Id);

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

    [Fact]
    public async Task Approve_and_suspend_pharmacy_and_lab_partner_accounts()
    {
        var pharmacyRegistration = await _host.Sender.Send(
            PharmacyRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);
        var labPartner = await SeedLabPartnerAsync();
        var controller = new AdminAccountsController(_host.Sender);

        var pharmacyApproved = Assert.IsType<AdminAccountDto>(
            Assert.IsType<OkObjectResult>(
                (await controller.ApproveAsync("pharmacies", pharmacyRegistration.PharmacyId, CancellationToken.None))
                .Result).Value);
        Assert.Equal("verified", pharmacyApproved.Status);

        var pharmacySuspended = Assert.IsType<AdminAccountDto>(
            Assert.IsType<OkObjectResult>(
                (await controller.SuspendAsync("pharmacies", pharmacyRegistration.PharmacyId, CancellationToken.None))
                .Result).Value);
        Assert.Equal("suspended", pharmacySuspended.Status);

        var labApproved = Assert.IsType<AdminAccountDto>(
            Assert.IsType<OkObjectResult>(
                (await controller.ApproveAsync("lab-partners", labPartner.Id, CancellationToken.None))
                .Result).Value);
        Assert.Equal("verified", labApproved.Status);

        var labSuspended = Assert.IsType<AdminAccountDto>(
            Assert.IsType<OkObjectResult>(
                (await controller.SuspendAsync("lab-partners", labPartner.Id, CancellationToken.None))
                .Result).Value);
        Assert.Equal("suspended", labSuspended.Status);
    }

    private async Task<LabPartner> SeedLabPartnerAsync()
    {
        var userManager = _host.GetRequiredService<UserManager<ApplicationUser>>();
        var email = $"lab-partner-{Guid.NewGuid():N}@example.com";
        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, PatientRegistrationTestHost.ValidPassword);
        Assert.True(createResult.Succeeded, string.Join(", ", createResult.Errors.Select(e => e.Description)));

        var roleResult = await userManager.AddToRoleAsync(user, ApplicationRoles.LabPartner);
        Assert.True(roleResult.Succeeded, string.Join(", ", roleResult.Errors.Select(e => e.Description)));

        var labPartner = LabPartner.Register(
            Guid.CreateVersion7(),
            user.Id,
            "Harare Diagnostics",
            $"LAB-{Guid.NewGuid():N}"[..12],
            "1 Lab Street, Harare",
            new GeoPoint(-17.83, 31.05),
            email,
            $"+2637{Random.Shared.Next(10_000_000, 99_999_999)}");

        await _host.GetRequiredService<ILabPartnerRepository>().AddAsync(labPartner, CancellationToken.None);
        return labPartner;
    }
}
