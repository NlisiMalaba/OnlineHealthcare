using HealthPlatform.Application.Behaviors;
using HealthPlatform.Application.MentalHealth.CrisisProtocol;

namespace HealthPlatform.Application.MentalHealth.CrisisProtocol.TriggerCrisisProtocolFromAiCallback;

public sealed record TriggerCrisisProtocolFromAiCallbackCommand(
    Guid PatientId,
    string Source,
    IReadOnlyList<string> MatchedKeywords) : ICommand<CrisisProtocolDto>;
