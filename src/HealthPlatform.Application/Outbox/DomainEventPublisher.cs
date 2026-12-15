using HealthPlatform.Application.Appointments.Notifications;
using HealthPlatform.Application.Admin.Configuration.Notifications;
using HealthPlatform.Application.Identity.Notifications;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Prescriptions.Notifications;
using HealthPlatform.Application.Payments.Notifications;
using HealthPlatform.Application.Search.Notifications;
using HealthPlatform.Application.Telemedicine.Notifications;
using HealthPlatform.Application.Ratings.Notifications;
using HealthPlatform.Domain.Appointments.Events;
using HealthPlatform.Domain.Admin.Events;
using HealthPlatform.Domain.Events;
using HealthPlatform.Domain.Identity.Events;
using HealthPlatform.Domain.Telemedicine.Events;
using HealthPlatform.Domain.Prescriptions.Events;
using HealthPlatform.Domain.Payments.Events;
using HealthPlatform.Domain.Ratings.Events;
using MediatR;

namespace HealthPlatform.Application.Outbox;

public sealed class DomainEventPublisher(IMediator mediator) : IDomainEventPublisher
{
    public Task PublishAsync(IDomainEvent domainEvent, CancellationToken ct) =>
        domainEvent switch
        {
            AccountLockedDomainEvent e => mediator.Publish(
                new AccountLockedNotification(e.UserId, e.LockoutEndUtc, e.FailedAttemptCount),
                ct),
            PatientRegisteredDomainEvent e => mediator.Publish(
                new PatientRegisteredNotification(e.PatientId, e.OccurredAtUtc),
                ct),
            PatientAccountErasureRequestedDomainEvent e => mediator.Publish(
                new PatientAccountErasureRequestedNotification(
                    e.PatientId,
                    e.UserId,
                    e.ErasedAtUtc,
                    e.ProfilePhotoStorageKey,
                    e.OccurredAtUtc),
                ct),
            DoctorRegisteredDomainEvent e => mediator.Publish(
                new DoctorRegisteredNotification(
                    e.DoctorId,
                    e.LicenseNumber,
                    e.FullName,
                    e.OccurredAtUtc),
                ct),
            DoctorLicenseVerifiedDomainEvent e => mediator.Publish(
                new DoctorLicenseVerifiedNotification(
                    e.DoctorId,
                    e.UserId,
                    e.FullName,
                    e.OccurredAtUtc),
                ct),
            DoctorLicenseRejectedDomainEvent e => mediator.Publish(
                new DoctorLicenseRejectedNotification(
                    e.DoctorId,
                    e.UserId,
                    e.FullName,
                    e.Reason,
                    e.OccurredAtUtc),
                ct),
            DoctorAvailabilityChangedDomainEvent e => mediator.Publish(
                new DoctorAvailabilityChangedNotification(e.DoctorId, e.OccurredAtUtc),
                ct),
            PaymentCompletedDomainEvent e => mediator.Publish(
                new PaymentCompletedNotification(e.AppointmentId, e.PaymentId, e.OccurredAtUtc),
                ct),
            PaymentFailedDomainEvent e => mediator.Publish(
                new PaymentFailedNotification(
                    e.PaymentId,
                    e.PatientId,
                    e.AppointmentId,
                    e.MedicationOrderId,
                    e.LabOrderId,
                    e.FailureCode,
                    e.FailureMessage,
                    e.RetentionExpiresAtUtc,
                    e.OccurredAtUtc),
                ct),
            AppointmentPaymentRetentionExpiredDomainEvent => Task.CompletedTask,
            AppointmentConfirmedDomainEvent e => mediator.Publish(
                new AppointmentConfirmedNotification(
                    e.AppointmentId,
                    e.PatientId,
                    e.DoctorId,
                    e.ScheduledAtUtc,
                    e.ConfirmedAtUtc,
                    e.OccurredAtUtc),
                ct),
            AppointmentCompletedDomainEvent e => mediator.Publish(
                new AppointmentCompletedNotification(
                    e.AppointmentId,
                    e.PatientId,
                    e.DoctorId,
                    e.CompletedAtUtc,
                    e.OccurredAtUtc),
                ct),
            AppointmentRescheduledDomainEvent e => mediator.Publish(
                new AppointmentRescheduledNotification(
                    e.AppointmentId,
                    e.PatientId,
                    e.DoctorId,
                    e.PreviousScheduledAtUtc,
                    e.NewScheduledAtUtc,
                    e.OccurredAtUtc),
                ct),
            AppointmentRefundRequestedDomainEvent => Task.CompletedTask,
            AppointmentLateCancellationPolicyAppliedDomainEvent => Task.CompletedTask,
            AppointmentCancelledDomainEvent e => mediator.Publish(
                new AppointmentCancelledNotification(
                    e.AppointmentId,
                    e.PatientId,
                    e.DoctorId,
                    e.SlotId,
                    e.ScheduledAtUtc,
                    e.CancelledAtUtc,
                    e.IsEarlyCancellation,
                    e.OccurredAtUtc),
                ct),
            DoctorProfileUpdatedDomainEvent e => mediator.Publish(
                new DoctorProfileUpdatedNotification(e.DoctorId, e.OccurredAtUtc),
                ct),
            TelemedicineSessionEndedDomainEvent e => mediator.Publish(
                new TelemedicineSessionEndedNotification(
                    e.SessionId,
                    e.AppointmentId,
                    e.PatientId,
                    e.DoctorId,
                    e.Mode,
                    e.DurationSeconds,
                    e.StartedAtUtc,
                    e.EndedAtUtc,
                    e.RecordingEnabled,
                    e.OccurredAtUtc),
                ct),
            PrescriptionIssuedDomainEvent e => mediator.Publish(
                new PrescriptionIssuedNotification(
                    e.PrescriptionId,
                    e.DoctorId,
                    e.PatientId,
                    e.HealthRecordId,
                    e.IssuedAtUtc,
                    e.ExpiresAtUtc,
                    e.OccurredAtUtc),
                ct),
            PrescriptionCancelledDomainEvent e => mediator.Publish(
                new PrescriptionCancelledNotification(
                    e.PrescriptionId,
                    e.DoctorId,
                    e.PatientId,
                    e.CancelledAtUtc,
                    e.OccurredAtUtc),
                ct),
            PrescriptionDispensedDomainEvent e => mediator.Publish(
                new PrescriptionDispensedNotification(
                    e.PrescriptionId,
                    e.PatientId,
                    e.MedicationName,
                    e.Dosage,
                    e.Frequency,
                    e.DurationDays,
                    e.DispensedAtUtc,
                    e.OccurredAtUtc),
                ct),
            DrugInteractionAlertDetectedDomainEvent e => mediator.Publish(
                new DrugInteractionAlertDetectedNotification(
                    e.DoctorId,
                    e.PatientId,
                    e.ProposedMedicationName,
                    e.InteractingMedicationName,
                    e.InteractionDescription,
                    e.OccurredAtUtc),
                ct),
            DoctorReviewSubmittedDomainEvent e => mediator.Publish(
                new DoctorReviewSubmittedNotification(
                    e.ReviewId,
                    e.AppointmentId,
                    e.PatientId,
                    e.DoctorId,
                    e.Rating,
                    e.Status,
                    e.SubmittedAtUtc,
                    e.OccurredAtUtc),
                ct),
            PlatformConfigurationUpdatedDomainEvent e => mediator.Publish(
                new PlatformConfigurationUpdatedNotification(
                    e.ConfigurationId,
                    e.UpdatedByAdminUserId,
                    e.UpdatedAtUtc,
                    e.OccurredAtUtc),
                ct),
            _ => Task.CompletedTask
        };
}
