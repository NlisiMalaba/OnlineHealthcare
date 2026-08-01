using System.Text;
using HealthPlatform.API.Controllers;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Payments;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Tests.Support;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Admin;

public sealed class AdminAnalyticsControllerTests : IAsyncLifetime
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
    public async Task Export_userGrowth_includes_registered_patient_and_doctor()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Analytics Patient",
                null,
                $"analytics-patient-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        await _host.Sender.Send(DoctorRegistrationTestData.CreateValidCommand(), CancellationToken.None);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var controller = new AdminAnalyticsController(_host.Sender);
        var result = await controller.ExportAsync(
            "userGrowth",
            today.AddDays(-7),
            today.AddDays(1),
            CancellationToken.None);

        var file = Assert.IsType<FileContentResult>(result);
        Assert.Equal("text/csv", file.ContentType);
        Assert.Contains("admin-user-growth-", file.FileDownloadName);

        var csv = Encoding.UTF8.GetString(file.FileContents).TrimStart('\uFEFF');
        Assert.Contains("period_date,entity_type,registrations_count", csv);
        Assert.Contains(",patient,", csv);
        Assert.Contains(",doctor,", csv);
    }

    [Fact]
    public async Task Export_revenue_includes_completed_payment()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Revenue Patient",
                null,
                $"revenue-patient-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.SingleAsync();
        var completionService = _host.GetRequiredService<IPaymentCompletionService>();
        await completionService.CompleteAsync(
            new CompletePaymentRequest(
                patient.Id,
                4200,
                "USD",
                PaymentMethod.Card,
                PaymentGatewayType.Stripe,
                "ref_admin_analytics",
                null,
                null,
                null,
                new DateTime(2026, 7, 20, 10, 0, 0, DateTimeKind.Utc)),
            CancellationToken.None);

        var controller = new AdminAnalyticsController(_host.Sender);
        var result = await controller.ExportAsync(
            "revenue",
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 31),
            CancellationToken.None);

        var file = Assert.IsType<FileContentResult>(result);
        var csv = Encoding.UTF8.GetString(file.FileContents).TrimStart('\uFEFF');
        Assert.Contains("2026-07-20,USD,1,4200", csv);
    }

    [Fact]
    public async Task Export_rejects_unknown_report_type()
    {
        var controller = new AdminAnalyticsController(_host.Sender);
        var result = await controller.ExportAsync(
            "unknown",
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 31),
            CancellationToken.None);

        Assert.IsType<ObjectResult>(result);
    }
}
