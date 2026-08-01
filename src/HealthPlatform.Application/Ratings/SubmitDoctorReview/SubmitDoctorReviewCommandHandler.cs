using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.Appointments;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.Ratings;
using MediatR;

namespace HealthPlatform.Application.Ratings.SubmitDoctorReview;

public sealed class SubmitDoctorReviewCommandHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IAppointmentRepository appointmentRepository,
    IDoctorReviewRepository doctorReviewRepository,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    IPlatformConfigurationProvider platformConfigurationProvider,
    TimeProvider timeProvider)
    : IRequestHandler<SubmitDoctorReviewCommand, DoctorReviewDto>
{
    public async Task<DoctorReviewDto> Handle(SubmitDoctorReviewCommand request, CancellationToken ct)
    {
        var patient = await ResolvePatientAsync(ct);
        var appointment = await appointmentRepository.GetByIdForPatientAsync(request.AppointmentId, patient.Id, ct)
            ?? throw new NotFoundException(
                DoctorReviewErrorCodes.AppointmentNotFound,
                "Appointment was not found.");

        EnsureAppointmentCompleted(appointment);

        var existingReview = await doctorReviewRepository.GetByAppointmentIdAsync(appointment.Id, ct);
        if (existingReview is not null)
        {
            throw new ConflictException(
                DoctorReviewErrorCodes.DuplicateRating,
                "A rating has already been submitted for this appointment.");
        }

        var platformConfiguration = await platformConfigurationProvider.GetAsync(ct);
        var submittedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        var review = DoctorReview.Submit(
            appointment.Id,
            patient.Id,
            appointment.DoctorId,
            request.Rating,
            request.ReviewText,
            submittedAtUtc,
            platformConfiguration.ProhibitedContentTerms);

        await doctorReviewRepository.AddAsync(review, ct);

        foreach (var domainEvent in review.DomainEvents)
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }

        review.ClearDomainEvents();
        return review.ToDto();
    }

    private async Task<Patient> ResolvePatientAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        return await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(
                DoctorReviewErrorCodes.PatientNotFound,
                "Patient profile was not found.");
    }

    private static void EnsureAppointmentCompleted(Appointment appointment)
    {
        if (appointment.Status != AppointmentStatus.Completed)
        {
            throw new DomainException(
                DoctorReviewErrorCodes.AppointmentNotCompleted,
                "Ratings can only be submitted after the consultation is marked complete.");
        }
    }
}
