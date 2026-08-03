using HealthPlatform.Application.Behaviors;
using HealthPlatform.Application.Prescriptions;

namespace HealthPlatform.Application.Prescriptions.ListPatientPrescriptions;

public sealed record ListPatientPrescriptionsQuery : IQuery<IReadOnlyList<PrescriptionDto>>;
