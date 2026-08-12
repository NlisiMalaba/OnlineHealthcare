using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Payments;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Payments;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Application.Identity.Erasure;

/// <summary>
/// Evaluates legal/business retention holds that must be cleared before patient PII erasure.
/// Clinical and completed financial records remain linked to the anonymized patient id.
/// </summary>
public sealed class PatientErasureRetentionEvaluator(
    IAppointmentRepository appointmentRepository,
    IPaymentRepository paymentRepository,
    IOptions<PatientErasureOptions> options,
    TimeProvider timeProvider) : IPatientErasureRetentionEvaluator
{
    public async Task<PatientErasureRetentionResult> EvaluateAsync(Guid patientId, CancellationToken ct)
    {
        var reasons = new List<string>();
        var settings = options.Value;
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        if (settings.BlockWhenFutureAppointmentsExist)
        {
            var appointments = await appointmentRepository.ListByPatientIdAsync(patientId, ct);
            var hasBlockingAppointment = appointments.Any(appointment =>
                appointment.ScheduledAtUtc >= nowUtc
                && appointment.Status is AppointmentStatus.PendingPayment or AppointmentStatus.Confirmed);

            if (hasBlockingAppointment)
            {
                reasons.Add("future_appointments");
            }
        }

        if (settings.BlockWhenPendingPaymentsExist)
        {
            var payments = await paymentRepository.ListForPatientAsync(patientId, ct);
            var hasBlockingPayment = payments.Any(payment =>
                payment.Status == PaymentStatus.Pending
                || (payment.Status == PaymentStatus.Failed
                    && payment.RetentionExpiresAtUtc is { } retentionExpires
                    && retentionExpires > nowUtc));

            if (hasBlockingPayment)
            {
                reasons.Add("pending_payments");
            }
        }

        return reasons.Count == 0
            ? PatientErasureRetentionResult.Allowed()
            : PatientErasureRetentionResult.Blocked(reasons.ToArray());
    }
}
