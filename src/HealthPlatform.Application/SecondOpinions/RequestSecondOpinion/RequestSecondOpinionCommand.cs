using MediatR;

namespace HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;

public sealed record RequestSecondOpinionCommand(
    Guid ConsultingDoctorId,
    IReadOnlyList<string> SharedSections) : IRequest<SecondOpinionDto>;
