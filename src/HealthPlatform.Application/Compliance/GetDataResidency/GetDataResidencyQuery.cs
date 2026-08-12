using MediatR;

namespace HealthPlatform.Application.Compliance.GetDataResidency;

public sealed record GetDataResidencyQuery : IRequest<DataResidencyDto>;

public sealed record DataResidencyDto(
    string ComplianceProfile,
    string DatabaseRegion,
    string EncryptionKeyRegion,
    string ObjectStorageRegion,
    bool RequireCoLocatedEncryptionKeys,
    bool IsEncryptionKeyCoLocatedWithDatabase);
