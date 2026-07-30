using HealthPlatform.API.Controllers;
using HealthPlatform.Application.Admin.Dashboard;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Payments;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Infrastructure.Identity;
using HealthPlatform.Infrastructure.Persistence.Entities;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Admin;

public sealed class AdminDashboardControllerTests : IAsyncLifetime
{
    private readonly FakeTimeProvider _timeProvider =
        new(new DateTime(2026, 7, 30, 12, 0, 0, DateTimeKind.Utc));

    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost(timeProvider: _timeProvider);
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task GetMetricsAsync_returns_platform_wide_counts_dau_and_transaction_volumes()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Admin Metrics Patient",
                null,
                $"admin-metrics-patient-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.SingleAsync();

        await _host.Sender.Send(DoctorRegistrationTestData.CreateValidCommand(), CancellationToken.None);
        await _host.Sender.Send(PharmacyRegistrationTestData.CreateValidCommand(), CancellationToken.None);
        await SeedLabPartnerUserAsync();

        _host.DbContext.UserDeviceFingerprints.Add(new UserDeviceFingerprint
        {
            Id = Guid.CreateVersion7(),
            UserId = patient.UserId,
            FingerprintHash = new string('a', 64),
            CreatedAtUtc = new DateTimeOffset(2026, 7, 30, 8, 0, 0, TimeSpan.Zero),
            LastSeenAtUtc = new DateTimeOffset(2026, 7, 30, 9, 0, 0, TimeSpan.Zero)
        });
        await _host.DbContext.SaveChangesAsync();

        var completionService = _host.GetRequiredService<IPaymentCompletionService>();
        await completionService.CompleteAsync(
            new CompletePaymentRequest(
                patient.Id,
                2500,
                "USD",
                PaymentMethod.Card,
                PaymentGatewayType.Stripe,
                "ref_admin_dashboard",
                null,
                null,
                null,
                new DateTime(2026, 7, 30, 10, 0, 0, DateTimeKind.Utc)),
            CancellationToken.None);

        var controller = new AdminDashboardController(_host.Sender);
        var result = await controller.GetMetricsAsync(null, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var metrics = Assert.IsType<AdminDashboardMetricsDto>(ok.Value);

        Assert.Equal(new DateOnly(2026, 7, 30), metrics.MetricsDate);
        Assert.Equal(1, metrics.TotalPatients);
        Assert.Equal(1, metrics.TotalDoctors);
        Assert.Equal(1, metrics.TotalPharmacies);
        Assert.Equal(1, metrics.TotalLabPartners);
        Assert.Equal(1, metrics.DailyActiveUsers);
        Assert.Equal(1, metrics.CompletedTransactionCount);
        Assert.Single(metrics.TransactionVolumes);
        Assert.Equal("USD", metrics.TransactionVolumes[0].Currency);
        Assert.Equal(2500, metrics.TransactionVolumes[0].TotalAmountMinorUnits);
        Assert.Equal(1, metrics.TransactionVolumes[0].CompletedTransactionCount);
    }

    private async Task SeedLabPartnerUserAsync()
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
            null,
            email,
            $"+2637{Random.Shared.Next(10_000_000, 99_999_999)}");

        await _host.GetRequiredService<ILabPartnerRepository>().AddAsync(labPartner, CancellationToken.None);
    }
}
