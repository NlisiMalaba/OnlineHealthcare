using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.NextOfKin;
using HealthPlatform.Domain.NextOfKin;
using MediatR;

namespace HealthPlatform.Application.EmergencyResponse.UpdateSosLocation;

public sealed class UpdateSosLocationCommandHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IEmergencyAlertRepository emergencyAlertRepository,
    IEmergencySosLocationBroadcaster locationBroadcaster,
    TimeProvider timeProvider)
    : IRequestHandler<UpdateSosLocationCommand, EmergencyAlertDto>
{
    public async Task<EmergencyAlertDto> Handle(UpdateSosLocationCommand request, CancellationToken ct)
    {
        var patient = await ResolvePatientAsync(ct);
        var alert = await emergencyAlertRepository.GetByIdAsync(request.AlertId, ct)
            ?? throw new NotFoundException(
                EmergencyResponseErrorCodes.AlertNotFound,
                "Emergency alert was not found.");

        if (alert.PatientId != patient.Id)
        {
            throw new AccessDeniedException("ACCESS_DENIED", "Emergency alert does not belong to the current patient.");
        }

        if (alert.IsResolved)
        {
            throw new ConflictException(
                EmergencyResponseErrorCodes.AlertAlreadyResolved,
                "Cannot update location for a resolved emergency alert.");
        }

        if (alert.TriggerSource is not (EmergencyAlertTriggerSource.ManualSos or EmergencyAlertTriggerSource.IotCollapse))
        {
            throw new AccessDeniedException("ACCESS_DENIED", "Location updates are only allowed for SOS alerts.");
        }

        alert.RecordLocation(request.Latitude, request.Longitude);
        await emergencyAlertRepository.UpdateAsync(alert, ct);
        await emergencyAlertRepository.SaveChangesAsync(ct);

        await locationBroadcaster.BroadcastLocationAsync(
            alert.Id,
            patient.Id,
            request.Latitude,
            request.Longitude,
            timeProvider.GetUtcNow().UtcDateTime,
            ct);

        return alert.ToDto();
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
