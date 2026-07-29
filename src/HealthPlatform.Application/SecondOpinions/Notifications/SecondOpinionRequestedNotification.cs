using MediatR;

namespace HealthPlatform.Application.SecondOpinions.Notifications;

public sealed record SecondOpinionRequestedNotification(
    Guid SecondOpinionId,
    Guid PatientId,
    Guid ConsultingDoctorId,
    IReadOnlyList<string> SharedSections,
    DateTime AccessGrantedAtUtc,
    DateTime CreatedAtUtc,
    DateTime OccurredAtUtc) : INotification;
