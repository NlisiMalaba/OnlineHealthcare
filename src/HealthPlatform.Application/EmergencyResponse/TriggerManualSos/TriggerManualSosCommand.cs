using HealthPlatform.Application.NextOfKin;
using MediatR;

namespace HealthPlatform.Application.EmergencyResponse.TriggerManualSos;

public sealed record TriggerManualSosCommand(
    double? Latitude,
    double? Longitude,
    string? TriggerReason = null) : IRequest<SosAlertResultDto>;
