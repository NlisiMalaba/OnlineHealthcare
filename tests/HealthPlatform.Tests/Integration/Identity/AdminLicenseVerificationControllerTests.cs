using HealthPlatform.API.Controllers;
using HealthPlatform.API.Requests.Identity;
using HealthPlatform.Application.Admin.LicenseVerifications;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Identity;

public sealed class AdminLicenseVerificationControllerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task ListPending_returns_queued_doctor_registrations_with_license_details()
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var controller = CreateController();
        var result = await controller.ListPendingAsync(ct: CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<PendingLicenseVerificationListDto>(ok.Value);
        Assert.Equal(1, payload.TotalCount);
        var item = Assert.Single(payload.Items);
        Assert.Equal(registration.DoctorId, item.DoctorId);
        Assert.Equal("Dr. Tendai Moyo", item.FullName);
        Assert.Equal("pending", item.VerificationStatus);
        Assert.False(string.IsNullOrWhiteSpace(item.LicenseNumber));
        Assert.False(string.IsNullOrWhiteSpace(item.CredentialsStorageKey));
    }

    [Fact]
    public async Task ListPending_excludes_doctors_after_verify()
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var controller = CreateController();
        await controller.VerifyDoctorLicenseAsync(registration.DoctorId, CancellationToken.None);

        var result = await controller.ListPendingAsync(ct: CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<PendingLicenseVerificationListDto>(ok.Value);
        Assert.Equal(0, payload.TotalCount);
        Assert.Empty(payload.Items);
    }

    [Fact]
    public async Task ListPending_excludes_doctors_after_reject()
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var controller = CreateController();
        await controller.RejectDoctorLicenseAsync(
            registration.DoctorId,
            new RejectDoctorLicenseRequest { Reason = "Credentials incomplete." },
            CancellationToken.None);

        var result = await controller.ListPendingAsync(ct: CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<PendingLicenseVerificationListDto>(ok.Value);
        Assert.Equal(0, payload.TotalCount);
        Assert.Empty(payload.Items);
    }

    [Fact]
    public async Task VerifyDoctorLicense_ReturnsVerifiedStatus()
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        var controller = CreateController();
        var result = await controller.VerifyDoctorLicenseAsync(registration.DoctorId, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<LicenseVerificationResultDto>(ok.Value);
        Assert.Equal("verified", payload.VerificationStatus);
        Assert.Null(payload.RejectionReason);

        var doctor = await _host.DbContext.Doctors.SingleAsync(d => d.Id == registration.DoctorId);
        Assert.Equal(DoctorVerificationStatus.Verified, doctor.VerificationStatus);
    }

    [Fact]
    public async Task RejectDoctorLicense_ReturnsRejectedStatusWithReason()
    {
        var registration = await _host.Sender.Send(
            DoctorRegistrationTestData.CreateValidCommand(),
            CancellationToken.None);

        const string reason = "Submitted credentials did not match the license number.";
        var controller = CreateController();
        var result = await controller.RejectDoctorLicenseAsync(
            registration.DoctorId,
            new RejectDoctorLicenseRequest { Reason = reason },
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<LicenseVerificationResultDto>(ok.Value);
        Assert.Equal("rejected", payload.VerificationStatus);
        Assert.Equal(reason, payload.RejectionReason);
    }

    private AdminLicenseVerificationController CreateController() =>
        new(_host.Sender)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
}
