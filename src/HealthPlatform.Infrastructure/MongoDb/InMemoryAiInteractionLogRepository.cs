using HealthPlatform.Application.AiAssistant;

namespace HealthPlatform.Infrastructure.MongoDb;

public sealed class InMemoryAiInteractionLogRepository : IAiInteractionLogRepository
{
    private readonly List<AiInteractionLogDto> _logs = [];

    public IReadOnlyList<AiInteractionLogDto> Logs => _logs;

    public Task<AiInteractionLogDto> AddAsync(AiInteractionLogCreateModel entry, CancellationToken ct)
    {
        var dto = new AiInteractionLogDto(
            Guid.CreateVersion7().ToString("N"),
            entry.PatientId,
            entry.InteractionType,
            entry.InputModality,
            entry.Language,
            entry.Symptoms,
            entry.SymptomText,
            entry.VoiceTranscript,
            entry.PossibleConditions,
            entry.RecommendedSpecialists,
            entry.RecommendedDoctorIds,
            entry.Disclaimer,
            entry.CreatedAtUtc);

        _logs.Add(dto);
        return Task.FromResult(dto);
    }

    public Task<IReadOnlyList<AiInteractionLogDto>> ListByPatientIdAsync(
        Guid patientId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken ct)
    {
        var logs = _logs
            .Where(log => log.PatientId == patientId)
            .Where(log => !fromUtc.HasValue || log.CreatedAtUtc >= fromUtc.Value)
            .Where(log => !toUtc.HasValue || log.CreatedAtUtc <= toUtc.Value)
            .OrderByDescending(log => log.CreatedAtUtc)
            .ToList();

        return Task.FromResult<IReadOnlyList<AiInteractionLogDto>>(logs);
    }
}
