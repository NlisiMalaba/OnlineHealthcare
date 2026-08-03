using FluentValidation;

namespace HealthPlatform.Application.HealthRecords.GetPatientHealthRecordForDoctor;

public sealed class GetPatientHealthRecordForDoctorQueryValidator
    : AbstractValidator<GetPatientHealthRecordForDoctorQuery>
{
    public GetPatientHealthRecordForDoctorQueryValidator()
    {
        RuleFor(query => query.PatientId).NotEmpty();
    }
}
