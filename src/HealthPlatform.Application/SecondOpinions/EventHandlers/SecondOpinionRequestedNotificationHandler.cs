using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.SecondOpinions.Notifications;
using MediatR;

namespace HealthPlatform.Application.SecondOpinions.EventHandlers;

public sealed class SecondOpinionRequestedNotificationHandler(
    IPatientRepository patientRepository,
    IDoctorRepository doctorRepository,
    ISecondOpinionRequestedNotifier notifier)
    : INotificationHandler<SecondOpinionRequestedNotification>
{
    public async Task Handle(SecondOpinionRequestedNotification notification, CancellationToken ct)
    {
        var patient = await patientRepository.GetByIdAsync(notification.PatientId, ct)
            ?? throw new NotFoundException(
                SecondOpinionErrorCodes.PatientNotFound,
                "Patient profile was not found.");

        var consultingDoctor = await doctorRepository.GetByIdAsync(notification.ConsultingDoctorId, ct)
            ?? throw new NotFoundException(
                SecondOpinionErrorCodes.DoctorNotFound,
                "Consulting doctor profile was not found.");

        await notifier.NotifySecondOpinionRequestedAsync(
            patient.UserId,
            consultingDoctor.UserId,
            notification.SecondOpinionId,
            notification.SharedSections,
            ct);
    }
}
