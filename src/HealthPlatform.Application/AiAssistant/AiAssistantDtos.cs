namespace HealthPlatform.Application.AiAssistant;

public sealed record PossibleConditionDto(
    string Code,
    string Name,
    double Confidence);

public sealed record RecommendedSpecialistDto(
    string Specialty,
    string Reason);

public sealed record RecommendedDoctorDto(
    Guid DoctorId,
    string Name,
    string Specialty,
    decimal AverageRating,
    int TotalReviews,
    decimal VirtualFee,
    decimal PhysicalFee,
    double? DistanceKilometers);

public sealed record SymptomCheckResultDto(
    string InteractionId,
    IReadOnlyList<PossibleConditionDto> PossibleConditions,
    IReadOnlyList<RecommendedSpecialistDto> RecommendedSpecialists,
    IReadOnlyList<RecommendedDoctorDto> RecommendedDoctors,
    string Disclaimer,
    string Language,
    MentalHealth.CrisisProtocol.CrisisProtocolDto CrisisProtocol);

public sealed record AiInteractionLogDto(
    string Id,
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

public sealed record AiSymptomCheckRequest(
    Guid PatientId,
    IReadOnlyList<string> Symptoms,
    string? SymptomText,
    string? VoiceTranscript,
    AiInputModality InputModality,
    string Language);

public sealed record AiSymptomCheckResponse(
    IReadOnlyList<PossibleConditionDto> PossibleConditions,
    IReadOnlyList<RecommendedSpecialistDto> RecommendedSpecialists,
    string Disclaimer,
    string Language,
    bool RequiresClinicalJudgment = true,
    bool ConsultDoctorRecommended = true);

public sealed record AiAskAssistantRequest(
    Guid PatientId,
    string Question,
    string Language);

public sealed record AiAskAssistantResponse(
    string Answer,
    bool RequiresClinicalJudgment,
    string? Disclaimer,
    bool ConsultDoctorRecommended,
    string Language);

public sealed record AskAiAssistantResultDto(
    string InteractionId,
    string Answer,
    bool RequiresClinicalJudgment,
    string? Disclaimer,
    bool ConsultDoctorRecommended,
    string Language,
    MentalHealth.CrisisProtocol.CrisisProtocolDto CrisisProtocol);

public sealed record AiEmergencyKeywordDetectionRequest(
    string Text,
    Guid? PatientId,
    string Source,
    bool NotifyMentalHealth,
    string Language);

public sealed record AiEmergencyContactOptionDto(
    string Name,
    string PhoneNumber,
    string? WebsiteUrl);

public sealed record AiEmergencyKeywordDetectionResponse(
    bool Detected,
    IReadOnlyList<string> MatchedKeywords,
    bool CrisisProtocolTrigger,
    string EmergencyServicesPrompt,
    IReadOnlyList<AiEmergencyContactOptionDto> EmergencyContactOptions,
    bool CallbackDispatched);
