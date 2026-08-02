using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Payments;
using HealthPlatform.Application.Payments.CreditLine;
using HealthPlatform.Application.Payments.CreditScoring;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Payments;
using HealthPlatform.Domain.Payments.CreditLine;
using HealthPlatform.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthPlatform.Tests.Integration.Payments.CreditScoring;

public sealed class RecalculatePatientCreditScoreIntegrationTests : IAsyncLifetime
{
    private PatientRegistrationTestHost _host = null!;

    public async Task InitializeAsync()
    {
        _host = new PatientRegistrationTestHost();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Recalculate_after_seeded_payments_updates_score_and_limit()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Score Patient",
                null,
                $"score-patient-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.SingleAsync();
        var creditLine = PatientCreditLine.Open(patient.Id, 10_000, 500m, "USD");
        await _host.GetRequiredService<IPatientCreditLineRepository>().AddAsync(creditLine, CancellationToken.None);
        await _host.DbContext.SaveChangesAsync();

        var paymentRepository = _host.GetRequiredService<IPaymentRepository>();
        var completedAt = DateTime.UtcNow;
        for (var i = 0; i < 10; i++)
        {
            var payment = Payment.RecordCompletion(
                patient.Id,
                1_000,
                "USD",
                PaymentMethod.Card,
                PaymentGatewayType.Stripe,
                $"ref-{i}",
                null,
                null,
                null,
                completedAt);
            payment.ClearDomainEvents();
            await paymentRepository.AddAsync(payment, CancellationToken.None);
        }

        await paymentRepository.SaveChangesAsync(CancellationToken.None);
        _host.CreditLimitChangedNotifier.Notifications.Clear();

        var result = await _host.Sender.Send(
            new RecalculatePatientCreditScoreCommand(patient.Id),
            CancellationToken.None);

        // 500 + min(10*15, 150) = 650; limit 31818
        Assert.Equal(650m, result.CreditScore);
        Assert.Equal(31_818, result.RecommendedCreditLimitMinorUnits);

        var updated = await _host.DbContext.PatientCreditLines.SingleAsync(c => c.PatientId == patient.Id);
        Assert.Equal(650m, updated.CreditScore);
        Assert.Equal(31_818, updated.CreditLimitMinorUnits);
        Assert.Single(_host.CreditLimitChangedNotifier.Notifications);
    }

    [Fact]
    public async Task Payment_completion_without_appointment_triggers_recalculate()
    {
        await _host.Sender.Send(
            new RegisterPatientCommand(
                PatientAuthProvider.Email,
                "Auto Score Patient",
                null,
                $"auto-score-{Guid.NewGuid():N}@example.com",
                PatientRegistrationTestHost.ValidPassword,
                null),
            CancellationToken.None);

        var patient = await _host.DbContext.Patients.SingleAsync();
        _host.CreditLimitChangedNotifier.Notifications.Clear();

        var completion = _host.GetRequiredService<IPaymentCompletionService>();
        await completion.CompleteAsync(
            new CompletePaymentRequest(
                patient.Id,
                2_500,
                "USD",
                PaymentMethod.Card,
                PaymentGatewayType.Stripe,
                "auto-ref",
                null,
                null,
                null,
                DateTime.UtcNow),
            CancellationToken.None);

        var line = await _host.DbContext.PatientCreditLines.SingleOrDefaultAsync(c => c.PatientId == patient.Id);
        Assert.NotNull(line);
        Assert.Equal(515m, line!.CreditScore); // 500 + 15
        Assert.Single(_host.CreditLimitChangedNotifier.Notifications);
    }
}
