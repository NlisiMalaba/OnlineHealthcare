using HealthPlatform.Domain.NextOfKin;

namespace HealthPlatform.Application.NextOfKin;

public sealed record EmergencyAlertContactDeliveryDto(
    Guid NextOfKinContactId,
    EmergencyAlertChannelDeliveryStatus SmsStatus,
    EmergencyAlertChannelDeliveryStatus PushStatus);

public sealed record EmergencyAlertDto(
    Guid Id,
    Guid PatientId,
    EmergencyAlertTriggerSource TriggerSource,
    Guid? TriggeredByDoctorId,
    Guid? AppointmentId,
    string TriggerReason,
    DateTime TriggeredAtUtc,
    EmergencyAlertOverallStatus OverallStatus,
    IReadOnlyList<EmergencyAlertContactDeliveryDto> ContactDeliveries,
    double? Latitude = null,
    double? Longitude = null,
    bool HasLocation = false,
    bool IsResolved = false,
    DateTime? ResolvedAtUtc = null,
    string? RespondingParty = null,
    string? Outcome = null,
    Guid? ResolvedByActorId = null);
