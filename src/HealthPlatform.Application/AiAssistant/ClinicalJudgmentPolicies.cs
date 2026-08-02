namespace HealthPlatform.Application.AiAssistant;

public static class ClinicalJudgmentPolicies
{
    public static readonly string[] Phrases =
    [
        "diagnose",
        "diagnosis",
        "what do i have",
        "do i have",
        "should i take",
        "dosage",
        "dose of",
        "prescribe",
        "prescription",
        "is it safe to",
        "treatment for",
        "am i sick",
        "do i need antibiotics",
        "which medication",
        "side effect",
        "can i stop taking",
        "is this serious",
        "do i need surgery",
        "what condition",
        "clinical advice"
    ];

    public const string DisclaimerEn =
        "This information is for educational purposes only and is not a medical diagnosis. Please consult a qualified doctor for clinical advice.";

    public const string DisclaimerFr =
        "Ces informations sont fournies à titre éducatif uniquement et ne constituent pas un diagnostic médical. Veuillez consulter un médecin qualifié pour un avis clinique.";

    public static bool RequiresClinicalJudgment(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var normalized = text.Trim().ToLowerInvariant();
        return Phrases.Any(phrase => normalized.Contains(phrase, StringComparison.Ordinal));
    }

    public static string DisclaimerFor(string language) =>
        language.StartsWith("fr", StringComparison.OrdinalIgnoreCase) ? DisclaimerFr : DisclaimerEn;
}
