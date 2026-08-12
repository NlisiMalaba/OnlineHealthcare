using FluentValidation;

namespace HealthPlatform.Application.Compliance.GetDataResidency;

public sealed class GetDataResidencyQueryValidator : AbstractValidator<GetDataResidencyQuery>
{
    public GetDataResidencyQueryValidator()
    {
        // Marker validator — query has no payload.
    }
}
