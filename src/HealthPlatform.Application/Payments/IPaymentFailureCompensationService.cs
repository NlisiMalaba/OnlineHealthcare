namespace HealthPlatform.Application.Payments;

public sealed record PaymentFailureCompensationResultDto(
    Guid PaymentId,
    bool AppointmentCompensated,
    bool MedicationOrderCompensated,
    bool SlotReleased);

/// <summary>
/// Executes compensating transactions for a failed payment after the pending retention window.
/// Idempotent: no-ops if the appointment/order is no longer awaiting payment.
/// </summary>
public interface IPaymentFailureCompensationService
{
    Task<PaymentFailureCompensationResultDto> CompensateAsync(Guid paymentId, CancellationToken ct);
}
