using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.AiAssistant.ListAiInteractionLogs;

public sealed class ListAiInteractionLogsQueryHandler(
    ICurrentUserAccessor currentUser,
    IPatientRepository patientRepository,
    IAiInteractionLogRepository interactionLogRepository)
    : IRequestHandler<ListAiInteractionLogsQuery, IReadOnlyList<AiInteractionLogDto>>
{
    public async Task<IReadOnlyList<AiInteractionLogDto>> Handle(
        ListAiInteractionLogsQuery request,
        CancellationToken ct)
    {
        var patient = await ResolvePatientAsync(ct);
        return await interactionLogRepository.ListByPatientIdAsync(
            patient.Id,
            request.FromUtc,
            request.ToUtc,
            ct);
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
