using System.Text.Json;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Appointments.Events;
using HealthPlatform.Domain.Admin.Events;
using HealthPlatform.Domain.Ratings.Events;
using HealthPlatform.Domain.Events;
using HealthPlatform.Domain.Identity.Events;
using HealthPlatform.Domain.Telemedicine.Events;
using HealthPlatform.Domain.Prescriptions.Events;
using HealthPlatform.Domain.Payments.Events;
using HealthPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Infrastructure.Outbox;

public sealed class OutboxDomainEventDispatcher(
    ApplicationDbContext db,
    IDomainEventPublisher publisher,
    ILogger<OutboxDomainEventDispatcher> logger) : IOutboxDomainEventDispatcher
{
    private const int BatchSize = 50;

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<int> DispatchPendingAsync(CancellationToken ct)
    {
        var pending = await db.DomainEventOutbox
            .Where(x => x.ProcessedAtUtc == null)
            .OrderBy(x => x.OccurredAtUtc)
            .Take(BatchSize)
            .ToListAsync(ct);

        if (pending.Count == 0)
        {
            return 0;
        }

        var dispatched = 0;
        foreach (var row in pending)
        {
            ct.ThrowIfCancellationRequested();
            var domainEvent = Deserialize(row.EventType, row.Payload);
            if (domainEvent is null)
            {
                logger.LogError("Skipping outbox row {OutboxId} with unknown event type {EventType}.", row.Id, row.EventType);
                row.ProcessedAtUtc = DateTime.UtcNow;
                continue;
            }

            await publisher.PublishAsync(domainEvent, ct);
            row.ProcessedAtUtc = DateTime.UtcNow;
            dispatched++;
        }

        await db.SaveChangesAsync(ct);
        return dispatched;
    }

    private static IDomainEvent? Deserialize(string eventType, string payload) =>
        eventType switch
        {
            "HealthPlatform.Domain.Identity.Events.AccountLockedDomainEvent" =>
                JsonSerializer.Deserialize<AccountLockedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Identity.Events.PatientRegisteredDomainEvent" =>
                JsonSerializer.Deserialize<PatientRegisteredDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Identity.Events.PatientAccountErasureRequestedDomainEvent" =>
                JsonSerializer.Deserialize<PatientAccountErasureRequestedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Identity.Events.DoctorRegisteredDomainEvent" =>
                JsonSerializer.Deserialize<DoctorRegisteredDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Identity.Events.DoctorLicenseVerifiedDomainEvent" =>
                JsonSerializer.Deserialize<DoctorLicenseVerifiedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Identity.Events.DoctorLicenseRejectedDomainEvent" =>
                JsonSerializer.Deserialize<DoctorLicenseRejectedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Identity.Events.DoctorAvailabilityChangedDomainEvent" =>
                JsonSerializer.Deserialize<DoctorAvailabilityChangedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Identity.Events.DoctorProfileUpdatedDomainEvent" =>
                JsonSerializer.Deserialize<DoctorProfileUpdatedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Appointments.Events.PaymentCompletedDomainEvent" =>
                JsonSerializer.Deserialize<PaymentCompletedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Payments.Events.PaymentFailedDomainEvent" =>
                JsonSerializer.Deserialize<PaymentFailedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Appointments.Events.AppointmentPaymentRetentionExpiredDomainEvent" =>
                JsonSerializer.Deserialize<AppointmentPaymentRetentionExpiredDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Appointments.Events.AppointmentConfirmedDomainEvent" =>
                JsonSerializer.Deserialize<AppointmentConfirmedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Appointments.Events.AppointmentCompletedDomainEvent" =>
                JsonSerializer.Deserialize<AppointmentCompletedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Appointments.Events.AppointmentCancelledDomainEvent" =>
                JsonSerializer.Deserialize<AppointmentCancelledDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Appointments.Events.AppointmentRefundRequestedDomainEvent" =>
                JsonSerializer.Deserialize<AppointmentRefundRequestedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Appointments.Events.AppointmentLateCancellationPolicyAppliedDomainEvent" =>
                JsonSerializer.Deserialize<AppointmentLateCancellationPolicyAppliedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Appointments.Events.AppointmentRescheduledDomainEvent" =>
                JsonSerializer.Deserialize<AppointmentRescheduledDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Telemedicine.Events.TelemedicineSessionEndedDomainEvent" =>
                JsonSerializer.Deserialize<TelemedicineSessionEndedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Prescriptions.Events.PrescriptionIssuedDomainEvent" =>
                JsonSerializer.Deserialize<PrescriptionIssuedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Prescriptions.Events.PrescriptionCancelledDomainEvent" =>
                JsonSerializer.Deserialize<PrescriptionCancelledDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Prescriptions.Events.PrescriptionDispensedDomainEvent" =>
                JsonSerializer.Deserialize<PrescriptionDispensedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Prescriptions.Events.DrugInteractionAlertDetectedDomainEvent" =>
                JsonSerializer.Deserialize<DrugInteractionAlertDetectedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Ratings.Events.DoctorReviewSubmittedDomainEvent" =>
                JsonSerializer.Deserialize<DoctorReviewSubmittedDomainEvent>(payload, SerializerOptions),
            "HealthPlatform.Domain.Admin.Events.PlatformConfigurationUpdatedDomainEvent" =>
                JsonSerializer.Deserialize<PlatformConfigurationUpdatedDomainEvent>(payload, SerializerOptions),
            _ => null
        };
}
