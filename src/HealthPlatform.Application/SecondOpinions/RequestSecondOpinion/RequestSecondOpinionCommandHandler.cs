using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.HealthRecords;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.SecondOpinions;
using MediatR;

namespace HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;

public sealed class RequestSecondOpinionCommandHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IDoctorRepository doctorRepository,
    IHealthRecordRepository healthRecordRepository,
    IHealthRecordAccessRepository healthRecordAccessRepository,
    IHealthRecordAccessAuditService healthRecordAccessAuditService,
    ISecondOpinionRepository secondOpinionRepository,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    TimeProvider timeProvider)
    : IRequestHandler<RequestSecondOpinionCommand, SecondOpinionDto>
{
    public async Task<SecondOpinionDto> Handle(RequestSecondOpinionCommand request, CancellationToken ct)
    {
        var patient = await ResolvePatientAsync(ct);
        var consultingDoctor = await ResolveVerifiedDoctorAsync(request.ConsultingDoctorId, ct);

        var healthRecord = await healthRecordRepository.GetByPatientIdAsync(patient.Id, ct)
            ?? throw new NotFoundException(
                SecondOpinionErrorCodes.HealthRecordNotFound,
                "Health record was not found.");

        var pendingRequest = await secondOpinionRepository.GetPendingByPatientAndDoctorAsync(
            patient.Id,
            consultingDoctor.Id,
            ct);

        if (pendingRequest is not null)
        {
            throw new ConflictException(
                SecondOpinionErrorCodes.PendingSecondOpinionExists,
                "A pending second opinion request already exists for this doctor.");
        }

        var activeGrant = await healthRecordAccessRepository.GetActiveGrantAsync(
            healthRecord.Id,
            consultingDoctor.Id,
            ct);

        if (activeGrant is not null)
        {
            throw new ConflictException(
                SecondOpinionErrorCodes.HealthRecordAccessAlreadyGranted,
                "Doctor already has active access to this health record.");
        }

        var createdAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        var secondOpinion = SecondOpinion.Request(
            patient.Id,
            consultingDoctor.Id,
            request.SharedSections,
            createdAtUtc);

        var access = HealthRecordAccess.Grant(
            healthRecord.Id,
            consultingDoctor.Id,
            HealthRecordAccessType.Sections,
            request.SharedSections,
            createdAtUtc);

        await secondOpinionRepository.AddAsync(secondOpinion, ct);
        await healthRecordAccessRepository.AddAsync(access, ct);

        await healthRecordAccessAuditService.LogGrantAsync(
            patient.Id,
            healthRecord.Id,
            consultingDoctor.Id,
            HealthRecordAccessType.Sections,
            ct);

        foreach (var domainEvent in secondOpinion.DomainEvents)
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }
        secondOpinion.ClearDomainEvents();

        return secondOpinion.ToDto();
    }

    private async Task<Patient> ResolvePatientAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        return await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(
                SecondOpinionErrorCodes.PatientNotFound,
                "Patient profile was not found.");
    }

    private async Task<Doctor> ResolveVerifiedDoctorAsync(Guid doctorId, CancellationToken ct)
    {
        var doctor = await doctorRepository.GetByIdAsync(doctorId, ct)
            ?? throw new NotFoundException(
                SecondOpinionErrorCodes.DoctorNotFound,
                "Doctor profile was not found.");

        if (doctor.VerificationStatus != DoctorVerificationStatus.Verified)
        {
            throw new DomainException(
                SecondOpinionErrorCodes.DoctorNotVerified,
                "Second opinion can only be requested from verified doctors.");
        }

        return doctor;
    }
}
