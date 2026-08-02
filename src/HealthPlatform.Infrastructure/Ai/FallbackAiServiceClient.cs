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
        var language = NormalizeLanguage(request.Language);
        var isFrench = language == "fr";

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
            ClinicalJudgmentPolicies.DisclaimerFor(language),
            language,
            RequiresClinicalJudgment: true,
            ConsultDoctorRecommended: true);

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

    public Task<AiAskAssistantResponse> AskAssistantAsync(
        AiAskAssistantRequest request,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var language = NormalizeLanguage(request.Language);
        var clinical = ClinicalJudgmentPolicies.RequiresClinicalJudgment(request.Question);
        var isFrench = language == "fr";

        if (clinical)
        {
            return Task.FromResult(new AiAskAssistantResponse(
                isFrench
                    ? "Je peux partager des informations générales sur la santé provenant de sources éducatives vérifiées. Pour les décisions médicales personnelles, un clinicien agréé doit examiner votre situation."
                    : "I can share general health information from verified educational sources. For personal medical decisions, a licensed clinician should review your situation.",
                true,
                ClinicalJudgmentPolicies.DisclaimerFor(language),
                true,
                language));
        }

        var lowered = request.Question.ToLowerInvariant();
        var isPlatform = lowered.Contains("book", StringComparison.Ordinal)
            || lowered.Contains("appointment", StringComparison.Ordinal)
            || lowered.Contains("platform", StringComparison.Ordinal)
            || lowered.Contains("app", StringComparison.Ordinal);

        var answer = isPlatform
            ? (isFrench
                ? "Vous pouvez prendre rendez-vous, gérer vos ordonnances et contacter les équipes de soins via la plateforme."
                : "You can book appointments, manage prescriptions, and message care teams through the platform.")
            : (isFrench
                ? "Je peux partager des informations générales sur la santé provenant de sources éducatives vérifiées."
                : "I can share general health information from verified educational sources.");

        return Task.FromResult(new AiAskAssistantResponse(
            answer,
            false,
            null,
            false,
            language));
    }

    private static string NormalizeLanguage(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return AiAssistantPolicies.DefaultLanguage;
        }

        var primary = language.Trim().ToLowerInvariant().Split('-', 2)[0];
        return primary is "en" or "fr" ? primary : AiAssistantPolicies.DefaultLanguage;
    }
}
