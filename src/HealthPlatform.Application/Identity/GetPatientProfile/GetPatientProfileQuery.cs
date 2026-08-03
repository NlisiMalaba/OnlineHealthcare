using HealthPlatform.Application.Behaviors;
using HealthPlatform.Application.Identity.UpdatePatientProfile;

namespace HealthPlatform.Application.Identity.GetPatientProfile;

public sealed record GetPatientProfileQuery : IQuery<PatientProfileDto>;
