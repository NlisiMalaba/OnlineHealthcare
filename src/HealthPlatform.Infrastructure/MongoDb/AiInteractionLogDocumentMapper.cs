using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Infrastructure.MongoDb.Documents;

namespace HealthPlatform.Infrastructure.MongoDb;

internal static class AiInteractionLogDocumentMapper
{
    public static AiInteractionLogDto ToDto(AiInteractionLogDocument document) =>
        new(
            document.Id.ToString(),
            document.PatientId,
            document.InteractionType,
            document.InputModality,
            document.Language,
            document.Symptoms,
            document.SymptomText,
            document.VoiceTranscript,
            document.PossibleConditions
                .Select(condition => new PossibleConditionDto(condition.Code, condition.Name, condition.Confidence))
                .ToList(),
            document.RecommendedSpecialists
                .Select(specialist => new RecommendedSpecialistDto(specialist.Specialty, specialist.Reason))
                .ToList(),
            document.RecommendedDoctorIds,
            document.Disclaimer,
            document.CreatedAtUtc);

    public static AiInteractionLogDocument ToDocument(AiInteractionLogCreateModel entry) =>
        new()
        {
            PatientId = entry.PatientId,
            InteractionType = entry.InteractionType,
            InputModality = entry.InputModality,
            Language = entry.Language,
            Symptoms = entry.Symptoms.ToList(),
            SymptomText = entry.SymptomText,
            VoiceTranscript = entry.VoiceTranscript,
            PossibleConditions = entry.PossibleConditions
                .Select(condition => new AiConditionDocument
                {
                    Code = condition.Code,
                    Name = condition.Name,
                    Confidence = condition.Confidence
                })
                .ToList(),
            RecommendedSpecialists = entry.RecommendedSpecialists
                .Select(specialist => new AiSpecialistDocument
                {
                    Specialty = specialist.Specialty,
                    Reason = specialist.Reason
                })
                .ToList(),
            RecommendedDoctorIds = entry.RecommendedDoctorIds.ToList(),
            Disclaimer = entry.Disclaimer,
            CreatedAtUtc = entry.CreatedAtUtc,
            IsDeleted = false
        };
}
