using HealthPlatform.Application.Behaviors;
using HealthPlatform.Domain.SecondOpinions;

namespace HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;

public sealed record RespondToSecondOpinionCommand(
    Guid SecondOpinionId,
    SecondOpinionResponseAction Action,
    string? ClinicalNotes,
    string? DeclineReason) : ICommand<SecondOpinionDto>;
