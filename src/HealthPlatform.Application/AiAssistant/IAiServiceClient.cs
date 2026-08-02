namespace HealthPlatform.Application.AiAssistant;

public interface IAiServiceClient
{
    Task<AiSymptomCheckResponse> AnalyzeSymptomsAsync(AiSymptomCheckRequest request, CancellationToken ct);

    Task<AiEmergencyKeywordDetectionResponse> DetectEmergencyKeywordsAsync(
        AiEmergencyKeywordDetectionRequest request,
        CancellationToken ct);

    Task<AiAskAssistantResponse> AskAssistantAsync(AiAskAssistantRequest request, CancellationToken ct);
}
