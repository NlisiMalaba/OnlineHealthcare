using FluentValidation;

namespace HealthPlatform.Application.Identity.RequestPatientAccountErasure;

public sealed class RequestPatientAccountErasureCommandValidator
    : AbstractValidator<RequestPatientAccountErasureCommand>
{
    public RequestPatientAccountErasureCommandValidator()
    {
        // Marker validator — command carries no payload; auth comes from ICurrentUserAccessor.
    }
}
