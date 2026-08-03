using FluentValidation;

namespace HealthPlatform.Application.Identity.GetPatientProfile;

public sealed class GetPatientProfileQueryValidator : AbstractValidator<GetPatientProfileQuery>
{
    public GetPatientProfileQueryValidator()
    {
    }
}
