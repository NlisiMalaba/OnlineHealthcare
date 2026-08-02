using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Domain.MentalHealth;

namespace HealthPlatform.Infrastructure.Ai;

/// <summary>
/// Local/dev fallback when AiService:BaseUrl is not configured.
/// </summary>
public sealed class FallbackAiServiceClient : IAiServiceClient
{
    public Task<AiSymptomCheckResponse> AnalyzeSymptomsAsync(
        AiSymptomCheckRequest request,
        CancellationToken ct)
    {
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? AiAssistantPolicies.DefaultLanguage
            : request.Language.Trim().ToLowerInvariant();

        var isFrench = language.StartsWith("fr", StringComparison.Ordinal);

        var response = new AiSymptomCheckResponse(
            [
                new PossibleConditionDto(
                    "general_unspecified",
                    isFrench
                        ? "Symptômes généraux nécessitant un avis clinique"
                        : "General symptoms requiring clinical review",
                    0.4)
            ],
            [
                new RecommendedSpecialistDto(
                    "General Practice",
                    isFrench
                        ? "Un médecin généraliste peut évaluer ces symptômes et orienter si nécessaire."
                        : "A general practitioner can assess these symptoms and refer if needed.")
            ],
            isFrench
                ? "Ces informations sont fournies à titre éducatif uniquement et ne constituent pas un diagnostic médical. Veuillez consulter un médecin qualifié pour un avis clinique."
                : "This information is for educational purposes only and is not a medical diagnosis. Please consult a qualified doctor for clinical advice.",
            isFrench ? "fr" : "en");

        return Task.FromResult(response);
    }

    public Task<AiEmergencyKeywordDetectionResponse> DetectEmergencyKeywordsAsync(
        AiEmergencyKeywordDetectionRequest request,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var detected = CrisisKeywordPolicies.ContainsCrisisKeyword(request.Text);
        if (!detected)
        {
            return Task.FromResult(new AiEmergencyKeywordDetectionResponse(
                false,
                [],
                false,
                string.Empty,
                [],
                false));
        }

        var matched = CrisisKeywordPolicies.Keywords
            .Where(keyword => request.Text.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var contacts = CrisisProtocolPolicies.DefaultHelplines
            .Select(helpline => new AiEmergencyContactOptionDto(
                helpline.Name,
                helpline.PhoneNumber,
                helpline.WebsiteUrl))
            .ToList();

        return Task.FromResult(new AiEmergencyKeywordDetectionResponse(
            true,
            matched,
            true,
            CrisisProtocolPolicies.EmergencyServicesPrompt,
            contacts,
            false));
    }
}
