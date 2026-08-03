using HealthPlatform.Application.NextOfKin;
using MediatR;

namespace HealthPlatform.Application.EmergencyResponse.ResolveEmergencyAlert;

public sealed record ResolveEmergencyAlertCommand(
    Guid AlertId,
    string RespondingParty,
    string Outcome,
    Guid? ResolvedByActorId = null) : IRequest<EmergencyAlertDto>;
