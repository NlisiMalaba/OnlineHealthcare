using System.Text.Json;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.NextOfKin;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Domain.NextOfKin;
using MediatR;

namespace HealthPlatform.Application.EmergencyResponse.ResolveEmergencyAlert;

public sealed class ResolveEmergencyAlertCommandHandler(
    IEmergencyAlertRepository emergencyAlertRepository,
    IAuditLogRepository auditLogRepository,
    IAuditContextAccessor auditContext,
    TimeProvider timeProvider)
    : IRequestHandler<ResolveEmergencyAlertCommand, EmergencyAlertDto>
{
    public async Task<EmergencyAlertDto> Handle(ResolveEmergencyAlertCommand request, CancellationToken ct)
    {
        var alert = await emergencyAlertRepository.GetByIdAsync(request.AlertId, ct)
            ?? throw new NotFoundException(
                EmergencyResponseErrorCodes.AlertNotFound,
                "Emergency alert was not found.");

        var resolvedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        var actorId = request.ResolvedByActorId ?? alert.PatientId;

        try
        {
            alert.Resolve(
                resolvedAtUtc,
                request.RespondingParty,
                request.Outcome,
                request.ResolvedByActorId);
        }
        catch (EmergencyAlertAlreadyResolvedException)
        {
            throw new ConflictException(
                EmergencyResponseErrorCodes.AlertAlreadyResolved,
                "Emergency alert has already been resolved.");
        }

        await emergencyAlertRepository.UpdateAsync(alert, ct);
        await emergencyAlertRepository.SaveChangesAsync(ct);

        var metadataJson = JsonSerializer.Serialize(new
        {
            alert_id = alert.Id,
            patient_id = alert.PatientId,
            resolution_time_utc = resolvedAtUtc,
            responding_party = request.RespondingParty.Trim(),
            outcome = request.Outcome.Trim(),
            resolved_by_actor_id = request.ResolvedByActorId
        });

        await auditLogRepository.AppendAsync(
            AuditLog.Create(
                actorId,
                request.ResolvedByActorId.HasValue ? AuditActorType.Admin : AuditActorType.System,
                AuditActions.EmergencyAlertResolved,
                "emergency_alert",
                alert.Id,
                resolvedAtUtc,
                auditContext.IpAddress,
                auditContext.UserAgent,
                metadataJson),
            ct);

        return alert.ToDto();
    }
}
