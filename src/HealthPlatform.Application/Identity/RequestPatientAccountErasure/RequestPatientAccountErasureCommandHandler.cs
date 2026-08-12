using System.Text.Json;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Auth;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity.Erasure;
using HealthPlatform.Application.NextOfKin;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Storage;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Domain.Identity;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.Identity.RequestPatientAccountErasure;

public sealed class RequestPatientAccountErasureCommandHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IPatientErasureRetentionEvaluator retentionEvaluator,
    IPatientIdentityAnonymizer identityAnonymizer,
    IUserLoginAccessService userLoginAccessService,
    INextOfKinRepository nextOfKinRepository,
    IStorageService storageService,
    IAuditLogRepository auditLogRepository,
    IAuditContextAccessor auditContext,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher,
    TimeProvider timeProvider,
    ILogger<RequestPatientAccountErasureCommandHandler> logger)
    : IRequestHandler<RequestPatientAccountErasureCommand, PatientAccountErasureDto>
{
    private static readonly JsonSerializerOptions MetadataSerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<PatientAccountErasureDto> Handle(
        RequestPatientAccountErasureCommand request,
        CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        var patient = await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(IdentityErrorCodes.PatientNotFound, "Patient profile was not found.");

        var retention = await retentionEvaluator.EvaluateAsync(patient.Id, ct);
        if (!retention.CanErase)
        {
            throw new DomainException(
                IdentityErrorCodes.PatientErasureBlockedByRetention,
                $"Account erasure is blocked by legal retention requirements: {string.Join(", ", retention.BlockingReasons)}.");
        }

        var erasedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        string? photoKey;
        try
        {
            photoKey = patient.ProfilePhotoStorageKey;
            patient.RequestErasure(erasedAtUtc);
        }
        catch (AccountAlreadyDeactivatedException)
        {
            throw new ConflictException(
                IdentityErrorCodes.PatientAlreadyErased,
                "Patient account has already been erased.");
        }

        var events = patient.DomainEvents.ToList();
        await patientRepository.UpdateAsync(patient, ct);
        patient.ClearDomainEvents();

        await AnonymizeNextOfKinAsync(patient.Id, ct);
        await identityAnonymizer.AnonymizeAsync(patient.UserId, patient.Id, ct);
        await userLoginAccessService.RestrictLoginAsync(patient.UserId, ct);

        if (!string.IsNullOrWhiteSpace(photoKey))
        {
            await storageService.DeleteAsync(photoKey, ct);
        }

        foreach (var domainEvent in events)
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }

        await auditLogRepository.AppendAsync(
            AuditLog.Create(
                patient.Id,
                AuditActorType.Patient,
                AuditActions.PatientAccountErasureRequested,
                "patient",
                patient.Id,
                erasedAtUtc,
                auditContext.IpAddress,
                auditContext.UserAgent,
                JsonSerializer.Serialize(
                    new { retention_checked = true, photo_deleted = photoKey is not null },
                    MetadataSerializerOptions)),
            ct);

        logger.LogInformation(
            "Patient account {PatientId} erased at {ErasedAtUtc} (trace-safe: no PII logged).",
            patient.Id,
            erasedAtUtc);

        return new PatientAccountErasureDto(patient.Id, erasedAtUtc, "erased");
    }

    private async Task AnonymizeNextOfKinAsync(Guid patientId, CancellationToken ct)
    {
        var listed = await nextOfKinRepository.ListByPatientIdAsync(patientId, ct);
        foreach (var summary in listed)
        {
            var contact = await nextOfKinRepository.GetByIdForPatientAsync(summary.Id, patientId, ct);
            if (contact is null)
            {
                continue;
            }

            contact.Anonymize();
            await nextOfKinRepository.UpdateAsync(contact, ct);
        }
    }
}
