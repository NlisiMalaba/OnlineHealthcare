using System.Text.Json;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.NextOfKin;
using HealthPlatform.Domain.Audit;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Domain.NextOfKin;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.EmergencyResponse;

public interface IEmergencyResponseOrchestrator
{
    Task<SosAlertResultDto> TriggerAsync(
        Patient patient,
        EmergencyAlertTriggerSource triggerSource,
        string triggerReason,
        double? latitude,
        double? longitude,
        CancellationToken ct);
}

public sealed class EmergencyResponseOrchestrator(
    IEmergencyAlertDispatchService emergencyAlertDispatchService,
    IEmergencySosPayloadBuilder payloadBuilder,
    IEmergencyServicesDispatchClient emergencyServicesDispatchClient,
    IAuditLogRepository auditLogRepository,
    IAuditContextAccessor auditContext,
    TimeProvider timeProvider,
    ILogger<EmergencyResponseOrchestrator> logger) : IEmergencyResponseOrchestrator
{
    public async Task<SosAlertResultDto> TriggerAsync(
        Patient patient,
        EmergencyAlertTriggerSource triggerSource,
        string triggerReason,
        double? latitude,
        double? longitude,
        CancellationToken ct)
    {
        ValidateLocationPair(latitude, longitude);

        var (summary, prescriptions) = await payloadBuilder.BuildAsync(patient, ct);

        var alert = await emergencyAlertDispatchService.DispatchAsync(
            new EmergencyAlertDispatchRequest(
                patient.Id,
                triggerSource,
                triggerReason,
                Latitude: latitude,
                Longitude: longitude),
            ct);

        var locationAvailable = latitude.HasValue && longitude.HasValue;
        var payload = new EmergencyServicesDispatchPayload(
            alert.Id,
            patient.Id,
            triggerSource.ToString(),
            triggerReason.Trim(),
            alert.TriggeredAtUtc,
            latitude,
            longitude,
            locationAvailable,
            summary,
            prescriptions);

        await emergencyServicesDispatchClient.DispatchAsync(payload, ct);

        await AppendTriggeredAuditAsync(patient, alert, triggerSource, locationAvailable, ct);

        if (!locationAvailable)
        {
            logger.LogWarning(
                "Emergency alert {AlertId} for patient {PatientId} triggered without GPS location.",
                alert.Id,
                patient.Id);
        }

        return new SosAlertResultDto(alert, true, locationAvailable, summary, prescriptions);
    }

    private async Task AppendTriggeredAuditAsync(
        Patient patient,
        EmergencyAlertDto alert,
        EmergencyAlertTriggerSource triggerSource,
        bool locationAvailable,
        CancellationToken ct)
    {
        var timestampUtc = timeProvider.GetUtcNow().UtcDateTime;
        var metadataJson = JsonSerializer.Serialize(new
        {
            alert_id = alert.Id,
            patient_id = patient.Id,
            trigger_source = triggerSource.ToString(),
            location_available = locationAvailable,
            next_of_kin_status = alert.OverallStatus.ToString()
        });

        var actorType = triggerSource == EmergencyAlertTriggerSource.ManualSos
            ? AuditActorType.Patient
            : AuditActorType.System;
        var actorId = triggerSource == EmergencyAlertTriggerSource.ManualSos
            ? patient.UserId
            : patient.Id;

        await auditLogRepository.AppendAsync(
            AuditLog.Create(
                actorId,
                actorType,
                AuditActions.EmergencySosTriggered,
                "emergency_alert",
                alert.Id,
                timestampUtc,
                auditContext.IpAddress,
                auditContext.UserAgent,
                metadataJson),
            ct);
    }

    private static void ValidateLocationPair(double? latitude, double? longitude)
    {
        if (latitude.HasValue == longitude.HasValue)
        {
            return;
        }

        throw new DomainException(
            EmergencyResponseErrorCodes.InvalidLocation,
            "Latitude and longitude must both be provided or both omitted.");
    }
}
