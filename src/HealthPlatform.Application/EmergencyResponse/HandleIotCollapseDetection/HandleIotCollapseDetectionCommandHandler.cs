using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Domain.NextOfKin;
using MediatR;

namespace HealthPlatform.Application.EmergencyResponse.HandleIotCollapseDetection;

public sealed class HandleIotCollapseDetectionCommandHandler(
    IPatientRepository patientRepository,
    IEmergencyResponseOrchestrator emergencyResponseOrchestrator)
    : IRequestHandler<HandleIotCollapseDetectionCommand, SosAlertResultDto>
{
    public async Task<SosAlertResultDto> Handle(HandleIotCollapseDetectionCommand request, CancellationToken ct)
    {
        var patient = await patientRepository.GetByIdAsync(request.PatientId, ct)
            ?? throw new NotFoundException(
                EmergencyResponseErrorCodes.PatientNotFound,
                "Patient profile was not found.");

        var reason = BuildTriggerReason(request);

        return await emergencyResponseOrchestrator.TriggerAsync(
            patient,
            EmergencyAlertTriggerSource.IotCollapse,
            reason,
            request.Latitude,
            request.Longitude,
            ct);
    }

    private static string BuildTriggerReason(HandleIotCollapseDetectionCommand request)
    {
        if (string.IsNullOrWhiteSpace(request.BiometricReadingType) || !request.ReadingValue.HasValue)
        {
            return request.TriggerReason.Trim();
        }

        return $"{request.TriggerReason.Trim()} ({request.BiometricReadingType.Trim()}={request.ReadingValue.Value})";
    }
}
