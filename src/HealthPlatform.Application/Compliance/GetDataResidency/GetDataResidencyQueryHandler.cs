using MediatR;

namespace HealthPlatform.Application.Compliance.GetDataResidency;

public sealed class GetDataResidencyQueryHandler(IDataResidencyAccessor residencyAccessor)
    : IRequestHandler<GetDataResidencyQuery, DataResidencyDto>
{
    public Task<DataResidencyDto> Handle(GetDataResidencyQuery request, CancellationToken ct)
    {
        var snapshot = residencyAccessor.Current;
        return Task.FromResult(new DataResidencyDto(
            snapshot.ComplianceProfile,
            snapshot.DatabaseRegion,
            snapshot.EncryptionKeyRegion,
            snapshot.ObjectStorageRegion,
            snapshot.RequireCoLocatedEncryptionKeys,
            snapshot.IsEncryptionKeyCoLocatedWithDatabase));
    }
}
