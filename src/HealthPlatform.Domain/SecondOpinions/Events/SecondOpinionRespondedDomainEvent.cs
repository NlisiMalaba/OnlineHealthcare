using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.SecondOpinions.Events;

public sealed record SecondOpinionRespondedDomainEvent(
    Guid SecondOpinionId,
    Guid PatientId,
    Guid ConsultingDoctorId,
    SecondOpinionStatus Status,
    string? ClinicalNotes,
    string? DeclineReason,
    string? ResponseEntryId,
    DateTime RespondedAtUtc) : DomainEvent;
