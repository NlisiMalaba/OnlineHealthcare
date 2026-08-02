namespace HealthPlatform.Application.AiAssistant;

public sealed record AiInteractionLogCreateModel(
    Guid PatientId,
    string InteractionType,
    string InputModality,
    string Language,
    IReadOnlyList<string> Symptoms,
    string? SymptomText,
    string? VoiceTranscript,
    IReadOnlyList<PossibleConditionDto> PossibleConditions,
    IReadOnlyList<RecommendedSpecialistDto> RecommendedSpecialists,
    IReadOnlyList<Guid> RecommendedDoctorIds,
    string Disclaimer,
    DateTime CreatedAtUtc);

public interface IAiInteractionLogRepository
{
    Task<AiInteractionLogDto> AddAsync(AiInteractionLogCreateModel entry, CancellationToken ct);

    Task<IReadOnlyList<AiInteractionLogDto>> ListByPatientIdAsync(
        Guid patientId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken ct);
}
