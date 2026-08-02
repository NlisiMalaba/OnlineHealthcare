using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Domain.MentalHealth;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.MentalHealth.CrisisProtocol;

public sealed class AiCrisisKeywordDetector(
    IAiServiceClient aiServiceClient,
    ILogger<AiCrisisKeywordDetector> logger) : ICrisisKeywordDetector
{
    public async Task<bool> ContainsCrisisKeywordAsync(string? input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        try
        {
            var detection = await aiServiceClient.DetectEmergencyKeywordsAsync(
                new AiEmergencyKeywordDetectionRequest(
                    input,
                    PatientId: null,
                    Source: "other",
                    NotifyMentalHealth: false,
                    Language: "en"),
                ct);

            return detection.Detected;
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "AI emergency keyword detection failed; falling back to local keyword policies.");
            return CrisisKeywordPolicies.ContainsCrisisKeyword(input);
        }
    }
}
