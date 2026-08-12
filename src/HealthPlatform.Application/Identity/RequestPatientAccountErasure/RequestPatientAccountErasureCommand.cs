using MediatR;

namespace HealthPlatform.Application.Identity.RequestPatientAccountErasure;

public sealed record RequestPatientAccountErasureCommand : IRequest<PatientAccountErasureDto>;

public sealed record PatientAccountErasureDto(
    Guid PatientId,
    DateTime ErasedAtUtc,
    string Status);
