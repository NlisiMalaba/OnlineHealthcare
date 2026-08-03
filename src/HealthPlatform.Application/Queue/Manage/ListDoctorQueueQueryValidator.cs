using FluentValidation;

namespace HealthPlatform.Application.Queue.Manage;

public sealed class ListDoctorQueueQueryValidator : AbstractValidator<ListDoctorQueueQuery>
{
    public ListDoctorQueueQueryValidator()
    {
    }
}
