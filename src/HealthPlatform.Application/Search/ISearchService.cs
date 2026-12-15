namespace HealthPlatform.Application.Search;

public interface ISearchService
{
    Task UpsertDoctorAsync(Guid doctorId, CancellationToken ct);

    Task RemoveDoctorAsync(Guid doctorId, CancellationToken ct);

    Task<DoctorSearchPageDto> SearchDoctorsAsync(DoctorSearchCriteria criteria, CancellationToken ct);
}
