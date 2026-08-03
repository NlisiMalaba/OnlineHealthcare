using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.NextOfKin;
using MediatR;

namespace HealthPlatform.Application.EmergencyResponse.TriggerManualSos;

public sealed class TriggerManualSosCommandHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IEmergencyResponseOrchestrator emergencyResponseOrchestrator)
    : IRequestHandler<TriggerManualSosCommand, SosAlertResultDto>
{
    private const string DefaultTriggerReason = "Manual SOS activated by patient.";

    public async Task<SosAlertResultDto> Handle(TriggerManualSosCommand request, CancellationToken ct)
    {
        var patient = await ResolvePatientAsync(ct);
        var reason = string.IsNullOrWhiteSpace(request.TriggerReason)
            ? DefaultTriggerReason
            : request.TriggerReason.Trim();

        return await emergencyResponseOrchestrator.TriggerAsync(
            patient,
            EmergencyAlertTriggerSource.ManualSos,
            reason,
            request.Latitude,
            request.Longitude,
            ct);
    }

    private async Task<Domain.Identity.Patient> ResolvePatientAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        return await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(
                EmergencyResponseErrorCodes.PatientNotFound,
                "Patient profile was not found.");
    }
}
