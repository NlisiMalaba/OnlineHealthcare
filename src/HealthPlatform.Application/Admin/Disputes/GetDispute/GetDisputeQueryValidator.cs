using FluentValidation;

namespace HealthPlatform.Application.Admin.Disputes.GetDispute;

public sealed class GetDisputeQueryValidator : AbstractValidator<GetDisputeQuery>
{
    public GetDisputeQueryValidator()
    {
        RuleFor(x => x.DisputeId).NotEmpty();
    }
}
