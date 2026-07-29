using HealthPlatform.Domain.Common;
using HealthPlatform.Domain.SecondOpinions.Events;

namespace HealthPlatform.Domain.SecondOpinions;

public sealed class SecondOpinion : Entity
{
    private SecondOpinion()
    {
        SharedSections = [];
    }

    public Guid PatientId { get; private set; }

    public Guid ConsultingDoctorId { get; private set; }

    public IReadOnlyList<string> SharedSections { get; private set; }

    public SecondOpinionStatus Status { get; private set; }

    public string? DeclineReason { get; private set; }

    public string? ClinicalNotes { get; private set; }

    public DateTime? AccessGrantedAtUtc { get; private set; }

    public DateTime? AccessRevokedAtUtc { get; private set; }

    public static SecondOpinion Request(
        Guid patientId,
        Guid consultingDoctorId,
        IReadOnlyCollection<string> sharedSections,
        DateTime createdAtUtc)
    {
        if (patientId == Guid.Empty)
        {
            throw new ArgumentException("Patient id is required.", nameof(patientId));
        }

        if (consultingDoctorId == Guid.Empty)
        {
            throw new ArgumentException("Consulting doctor id is required.", nameof(consultingDoctorId));
        }

        EnsureUtcTimestamp(createdAtUtc, nameof(createdAtUtc));

        var sections = sharedSections
            .Select(section => section.Trim())
            .Where(section => section.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (sections.Length == 0)
        {
            throw new ArgumentException(
                "At least one valid health record section must be shared.",
                nameof(sharedSections));
        }

        var secondOpinion = new SecondOpinion
        {
            Id = Guid.CreateVersion7(),
            PatientId = patientId,
            ConsultingDoctorId = consultingDoctorId,
            SharedSections = sections,
            Status = SecondOpinionStatus.Pending,
            AccessGrantedAtUtc = createdAtUtc,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = createdAtUtc
        };

        secondOpinion.RaiseDomainEvent(new SecondOpinionRequestedDomainEvent(
            secondOpinion.Id,
            secondOpinion.PatientId,
            secondOpinion.ConsultingDoctorId,
            secondOpinion.SharedSections,
            createdAtUtc,
            createdAtUtc));

        return secondOpinion;
    }

    private static void EnsureUtcTimestamp(DateTime value, string parameterName)
    {
        if (value == default || value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Timestamp must be UTC.", parameterName);
        }
    }
}
