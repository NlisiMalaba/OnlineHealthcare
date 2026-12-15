using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Payments;
using HealthPlatform.Application.Payments.ListPatientTransactionHistory;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Payments;

public sealed class ListPatientTransactionHistoryQueryHandlerTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Transaction_history_includes_completed_and_failed_payments()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "History Patient",
                null,
                $"history-patient-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.SingleAsync();
        _host.CurrentUser.UserId = patient.UserId;

        var completionService = _host.GetRequiredService<IPaymentCompletionService>();
        var completed = await completionService.CompleteAsync(
            new CompletePaymentRequest(
                patient.Id,
                3200,
                "USD",
                PaymentMethod.Card,
                PaymentGatewayType.Flutterwave,
                "ref_completed",
                null,
                null,
                null,
                DateTime.UtcNow.AddMinutes(-5)),
            CancellationToken.None);

        var failureService = _host.GetRequiredService<IPaymentFailureService>();
        var failed = await failureService.RecordFailureAsync(
            new RecordPaymentFailureRequest(
                patient.Id,
                1800,
                "USD",
                PaymentMethod.MobileMoney,
                PaymentGatewayType.Flutterwave,
                "ref_failed",
                null,
                null,
                null,
                "processing_error",
                "Payment could not be processed.",
                DateTime.UtcNow.AddMinutes(-2)),
            CancellationToken.None);

        var history = await _host.Sender.Send(new ListPatientTransactionHistoryQuery(), CancellationToken.None);

        var completedEntry = history.Single(item => item.PaymentId == completed.PaymentId);
        Assert.Equal(PatientTransactionCategory.ConsultationFee, completedEntry.Category);
        Assert.Equal("Completed", completedEntry.Status);
        Assert.NotNull(completedEntry.ReceiptUrl);

        var failedEntry = history.Single(item => item.EntryId == failed.PaymentId);
        Assert.Equal("Failed", failedEntry.Status);
        Assert.Null(failedEntry.ReceiptUrl);

        Assert.True(history[0].OccurredAtUtc >= history[^1].OccurredAtUtc);
    }
}
