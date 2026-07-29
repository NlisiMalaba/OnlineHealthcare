using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Security;
using HealthPlatform.Domain.SecondOpinions;
using MediatR;

namespace HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;

public sealed class RespondToSecondOpinionCommandHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IHealthRecordRepository healthRecordRepository,
    IHealthRecordEntryRepository healthRecordEntryRepository,
    ISecondOpinionRepository secondOpinionRepository,
    ISecondOpinionAccessRevocationService secondOpinionAccessRevocationService,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    TimeProvider timeProvider)
    : IRequestHandler<RespondToSecondOpinionCommand, SecondOpinionDto>
{
    public async Task<SecondOpinionDto> Handle(RespondToSecondOpinionCommand request, CancellationToken ct)
    {
        var consultingDoctor = await ResolveDoctorAsync(ct);
        var secondOpinion = await secondOpinionRepository.GetByIdAsync(request.SecondOpinionId, ct)
            ?? throw new NotFoundException(
                SecondOpinionErrorCodes.SecondOpinionNotFound,
                "Second opinion request was not found.");

        if (secondOpinion.ConsultingDoctorId != consultingDoctor.Id)
        {
            throw new AccessDeniedException(
                SecondOpinionErrorCodes.SecondOpinionAccessDenied,
                "Only the consulting doctor can respond to this second opinion request.");
        }

        var respondedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        try
        {
            switch (request.Action)
            {
                case SecondOpinionResponseAction.Accept:
                    var healthRecord = await healthRecordRepository.GetByPatientIdAsync(secondOpinion.PatientId, ct)
                        ?? throw new NotFoundException(
                            SecondOpinionErrorCodes.HealthRecordNotFound,
                            "Patient health record was not found.");

                    var responseEntry = new HealthRecordSecondOpinionResponseEntry(
                        healthRecord.Id,
                        secondOpinion.PatientId,
                        consultingDoctor.Id,
                        secondOpinion.Id,
                        request.ClinicalNotes!.Trim(),
                        respondedAtUtc);

                    var responseReference = await healthRecordEntryRepository.AddSecondOpinionResponseEntryAsync(
                        responseEntry,
                        ct);

                    secondOpinion.AcceptWithResponse(
                        request.ClinicalNotes!,
                        responseReference.EntryDocumentId,
                        respondedAtUtc);
                    break;
                case SecondOpinionResponseAction.Decline:
                    secondOpinion.Decline(request.DeclineReason!, respondedAtUtc);
                    break;
                default:
                    throw new DomainException(
                        SecondOpinionErrorCodes.SecondOpinionResponseNotAllowed,
                        "Unsupported second opinion response action.");
            }
        }
        catch (SecondOpinionResponseNotAllowedException ex)
        {
            throw new DomainException(
                SecondOpinionErrorCodes.SecondOpinionResponseNotAllowed,
                ex.Message);
        }

        await secondOpinionAccessRevocationService.RevokeAccessAsync(secondOpinion, respondedAtUtc, ct);

        await secondOpinionRepository.UpdateAsync(secondOpinion, ct);
        foreach (var domainEvent in secondOpinion.DomainEvents)
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }
        secondOpinion.ClearDomainEvents();

        return secondOpinion.ToDto();
    }

    private async Task<Domain.Identity.Doctor> ResolveDoctorAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        return await doctorRepository.GetByUserIdWithSlotsAsync(userId, ct)
            ?? throw new NotFoundException(
                SecondOpinionErrorCodes.DoctorNotFound,
                "Doctor profile was not found.");
    }
}
