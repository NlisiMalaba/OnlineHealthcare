using MediatR;

namespace HealthPlatform.Application.SecondOpinions.Notifications;

public sealed record SecondOpinionRespondedNotification(
    Guid SecondOpinionId,
    Guid PatientId,
    Guid ConsultingDoctorId,
    string Status,
    string? ClinicalNotes,
    string? DeclineReason,
    string? ResponseEntryId,
    DateTime RespondedAtUtc,
    DateTime OccurredAtUtc) : INotification;
