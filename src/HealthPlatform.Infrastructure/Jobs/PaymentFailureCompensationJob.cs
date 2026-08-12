using Hangfire;
using HealthPlatform.Application.Payments;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Jobs;

/// <summary>
/// Hangfire job that runs payment-failure compensating transactions after the retention window
/// (releases Redis slot hold and expires pending appointment/order).
/// </summary>
public sealed class PaymentFailureCompensationJob(
    IPaymentFailureCompensationService compensationService,
    ILogger<PaymentFailureCompensationJob> logger)
{
    [AutomaticRetry(Attempts = 3)]
    public async Task CompensateAsync(Guid paymentId, CancellationToken ct = default)
    {
        var result = await compensationService.CompensateAsync(paymentId, ct);
        logger.LogInformation(
            "Payment failure compensation job finished for {PaymentId} (appointment={Appointment}, order={Order}, slot={Slot}).",
            result.PaymentId,
            result.AppointmentCompensated,
            result.MedicationOrderCompensated,
            result.SlotReleased);
    }

    public void Compensate(Guid paymentId) =>
        CompensateAsync(paymentId, CancellationToken.None).GetAwaiter().GetResult();
}
