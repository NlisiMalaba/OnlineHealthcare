using HealthPlatform.API.Requests.AiAssistant;
using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.AiAssistant.AskAiAssistant;
using HealthPlatform.Application.AiAssistant.RunSymptomCheck;

namespace HealthPlatform.API.Mapping;

public static class AiAssistantCommandMapper
{
    public static RunSymptomCheckCommand ToRunSymptomCheckCommand(RunSymptomCheckRequest request)
    {
        var modality = ParseModality(request.InputModality);
        return new RunSymptomCheckCommand(
            request.Symptoms,
            request.SymptomText,
            request.VoiceTranscript,
            modality,
            request.Language);
    }

    public static AskAiAssistantCommand ToAskAiAssistantCommand(AskAiAssistantRequest request) =>
        new(request.Question, request.Language);

    private static AiInputModality ParseModality(string? value)
    {
        if (string.Equals(value, "voice", StringComparison.OrdinalIgnoreCase))
        {
            return AiInputModality.Voice;
        }

        return AiInputModality.Text;
    }
}
