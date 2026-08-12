using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.Appointments.Events;

/// <summary>
/// Raised when a pending-payment appointment is expired by payment-failure compensation
/// after the retention window, releasing the slot for other bookings.
/// </summary>
public sealed record AppointmentPaymentRetentionExpiredDomainEvent(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    Guid SlotId,
    Guid? PaymentId,
    DateTime ExpiredAtUtc) : DomainEvent;
