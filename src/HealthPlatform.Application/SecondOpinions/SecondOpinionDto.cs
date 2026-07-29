namespace HealthPlatform.Application.SecondOpinions;

public sealed record SecondOpinionDto(
    Guid Id,
    Guid PatientId,
    Guid ConsultingDoctorId,
    IReadOnlyList<string> SharedSections,
    string Status,
    DateTime? AccessGrantedAtUtc,
    DateTime? AccessRevokedAtUtc,
    DateTime CreatedAtUtc);
