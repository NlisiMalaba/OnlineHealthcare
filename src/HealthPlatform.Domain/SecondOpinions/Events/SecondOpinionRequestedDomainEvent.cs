using HealthPlatform.Domain.Events;

namespace HealthPlatform.Domain.SecondOpinions.Events;

public sealed record SecondOpinionRequestedDomainEvent(
    Guid SecondOpinionId,
    Guid PatientId,
    Guid ConsultingDoctorId,
    IReadOnlyList<string> SharedSections,
    DateTime AccessGrantedAtUtc,
    DateTime CreatedAtUtc) : DomainEvent;
