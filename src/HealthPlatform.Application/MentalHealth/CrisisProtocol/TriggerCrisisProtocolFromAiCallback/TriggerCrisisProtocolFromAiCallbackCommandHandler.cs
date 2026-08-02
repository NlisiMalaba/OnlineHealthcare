using MediatR;

namespace HealthPlatform.Application.MentalHealth.CrisisProtocol.TriggerCrisisProtocolFromAiCallback;

public sealed class TriggerCrisisProtocolFromAiCallbackCommandHandler(
    ICrisisProtocolService crisisProtocolService)
    : IRequestHandler<TriggerCrisisProtocolFromAiCallbackCommand, CrisisProtocolDto>
{
    public Task<CrisisProtocolDto> Handle(
        TriggerCrisisProtocolFromAiCallbackCommand request,
        CancellationToken ct)
    {
        var source = MapSource(request.Source);
        var inputText = string.Join(' ', request.MatchedKeywords);

        return crisisProtocolService.TryTriggerAsync(
            request.PatientId,
            inputText,
            source,
            forceTrigger: true,
            ct);
    }

    private static CrisisProtocolInputSource MapSource(string source) =>
        source.Trim().ToLowerInvariant() switch
        {
            "mood_log" => CrisisProtocolInputSource.MoodLog,
            "ai_assistant" => CrisisProtocolInputSource.AiAssistant,
            _ => CrisisProtocolInputSource.AiAssistant
        };
}
