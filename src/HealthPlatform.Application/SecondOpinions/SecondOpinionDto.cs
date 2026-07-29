namespace HealthPlatform.Application.SecondOpinions;

public sealed record SecondOpinionDto(
    Guid Id,
    Guid PatientId,
    Guid ConsultingDoctorId,
    IReadOnlyList<string> SharedSections,
    string Status,
    string? ClinicalNotes,
    string? DeclineReason,
    string? ResponseEntryId,
    DateTime? AccessGrantedAtUtc,
    DateTime? AccessRevokedAtUtc,
    DateTime? RespondedAtUtc,
    DateTime CreatedAtUtc);
