using HealthPlatform.Application.Behaviors;
using HealthPlatform.Application.HealthRecords;

namespace HealthPlatform.Application.HealthRecords.GetPatientHealthRecordForDoctor;

public sealed record GetPatientHealthRecordForDoctorQuery(Guid PatientId)
    : IQuery<PatientHealthRecordDto>;
