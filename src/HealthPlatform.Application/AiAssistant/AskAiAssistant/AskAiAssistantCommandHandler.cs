using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.MentalHealth.CrisisProtocol;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HealthPlatform.Application.AiAssistant.AskAiAssistant;

public sealed class AskAiAssistantCommandHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IAiServiceClient aiServiceClient,
    IAiInteractionLogRepository interactionLogRepository,
    ICrisisProtocolService crisisProtocolService,
    TimeProvider timeProvider,
    ILogger<AskAiAssistantCommandHandler> logger)
    : IRequestHandler<AskAiAssistantCommand, AskAiAssistantResultDto>
{
    public async Task<AskAiAssistantResultDto> Handle(AskAiAssistantCommand request, CancellationToken ct)
    {
        var patient = await ResolvePatientAsync(ct);
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? AiAssistantPolicies.DefaultLanguage
            : request.Language.Trim();
        var question = request.Question.Trim();

        var crisisProtocol = await crisisProtocolService.TryTriggerAsync(
            patient.Id,
            question,
            CrisisProtocolInputSource.AiAssistant,
            ct);

        var answer = await aiServiceClient.AskAssistantAsync(
            new AiAskAssistantRequest(patient.Id, question, language),
            ct);

        EnsureClinicalDisclaimer(answer);

        var log = await interactionLogRepository.AddAsync(
            new AiInteractionLogCreateModel(
                patient.Id,
                AiAssistantPolicies.InteractionTypeAsk,
                AiInputModality.Text.ToString().ToLowerInvariant(),
                answer.Language,
                Symptoms: [],
                SymptomText: question,
                VoiceTranscript: null,
                PossibleConditions: [],
                RecommendedSpecialists: [],
                RecommendedDoctorIds: [],
                Disclaimer: answer.Disclaimer ?? string.Empty,
                CreatedAtUtc: timeProvider.GetUtcNow().UtcDateTime),
            ct);

        logger.LogInformation(
            "AI assistant ask completed for patient {PatientId} interaction {InteractionId} clinical_judgment {ClinicalJudgment}.",
            patient.Id,
            log.Id,
            answer.RequiresClinicalJudgment);

        return new AskAiAssistantResultDto(
            log.Id,
            answer.Answer,
            answer.RequiresClinicalJudgment,
            answer.Disclaimer,
            answer.ConsultDoctorRecommended,
            answer.Language,
            crisisProtocol);
    }

    private static void EnsureClinicalDisclaimer(AiAskAssistantResponse answer)
    {
        if (!answer.RequiresClinicalJudgment)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(answer.Disclaimer))
        {
            throw new DomainException(
                AiAssistantErrorCodes.AiServiceUnavailable,
                "Clinical responses must include an informational disclaimer.");
        }
    }

    private async Task<Domain.Identity.Patient> ResolvePatientAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new AccessDeniedException("ACCESS_DENIED", "Authenticated user id is required.");

        return await patientRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(
                AiAssistantErrorCodes.PatientNotFound,
                "Patient profile was not found.");
    }
}
