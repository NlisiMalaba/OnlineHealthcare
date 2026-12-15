using HealthPlatform.Domain.Payments;

namespace HealthPlatform.Application.Payments;

public static class PaymentMappings
{
    public static PatientTransactionHistoryItemDto ToHistoryItem(
        Payment payment,
        string? receiptUrl) =>
        new(
            payment.Id,
            ResolvePaymentCategory(payment),
            ResolvePaymentDescription(payment),
            payment.AmountMinorUnits,
            payment.Currency,
            payment.Status.ToString(),
            payment.CompletedAtUtc ?? payment.FailedAtUtc ?? payment.CreatedAtUtc,
            payment.Id,
            receiptUrl);

    private static PatientTransactionCategory ResolvePaymentCategory(Payment payment)
    {
        if (payment.AppointmentId is not null)
        {
            return PatientTransactionCategory.ConsultationFee;
        }

        if (payment.MedicationOrderId is not null)
        {
            return PatientTransactionCategory.MedicationCost;
        }

        if (payment.LabOrderId is not null)
        {
            return PatientTransactionCategory.LabTestCharge;
        }

        return PatientTransactionCategory.ConsultationFee;
    }

    private static string ResolvePaymentDescription(Payment payment) =>
        payment.PaymentMethod switch
        {
            PaymentMethod.CreditLine => "Consultation fee (credit line)",
            PaymentMethod.Instalment => "Healthcare expense (instalment plan)",
            PaymentMethod.MobileMoney => "Consultation fee (mobile money)",
            _ => "Consultation fee"
        };
}
