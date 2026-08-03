using HealthPlatform.Application.NextOfKin;
using MediatR;

namespace HealthPlatform.Application.EmergencyResponse.UpdateSosLocation;

public sealed record UpdateSosLocationCommand(
    Guid AlertId,
    double Latitude,
    double Longitude) : IRequest<EmergencyAlertDto>;
