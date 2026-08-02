namespace HealthPlatform.Application.AiAssistant;

public static class AiAssistantPolicies
{
    public const int MaxSymptoms = 50;

    public const int MaxSymptomLength = 200;

    public const int MaxSymptomTextLength = 4000;

    public const int MaxLanguageLength = 16;

    public const int MaxSpecialtiesForDoctorSearch = 2;

    public const int DoctorsPerSpecialty = 5;

    public const string DefaultLanguage = "en";

    public const string InteractionTypeSymptomCheck = "symptom_check";

    public const string InteractionTypeAsk = "ask";

    public const int MaxQuestionLength = 4000;
}

public static class AiAssistantErrorCodes
{
    public const string PatientNotFound = "PATIENT_NOT_FOUND";

    public const string EmptySymptoms = "EMPTY_SYMPTOMS";

    public const string EmptyQuestion = "EMPTY_QUESTION";

    public const string AiServiceUnavailable = "AI_SERVICE_UNAVAILABLE";
}

public enum AiInputModality
{
    Text = 0,
    Voice = 1
}
