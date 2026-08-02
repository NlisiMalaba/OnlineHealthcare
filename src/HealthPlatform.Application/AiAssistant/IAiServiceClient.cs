namespace HealthPlatform.Application.AiAssistant;

public interface IAiServiceClient
{
    Task<AiSymptomCheckResponse> AnalyzeSymptomsAsync(AiSymptomCheckRequest request, CancellationToken ct);
}
