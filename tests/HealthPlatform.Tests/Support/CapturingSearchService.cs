using HealthPlatform.Application.Search;

namespace HealthPlatform.Tests.Support;

public sealed class CapturingSearchService : ISearchService
{
    private IReadOnlyList<DoctorSearchMatchDto> _doctorSearchResults = [];

    public List<Guid> DoctorUpserts { get; } = [];

    public List<Guid> DoctorRemovals { get; } = [];

    public DoctorSearchCriteria? LastDoctorSearchCriteria { get; private set; }

    public void SeedDoctorSearchResults(IReadOnlyList<DoctorSearchMatchDto> results) =>
        _doctorSearchResults = results;

    public Task UpsertDoctorAsync(Guid doctorId, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        DoctorUpserts.Add(doctorId);
        return Task.CompletedTask;
    }

    public Task RemoveDoctorAsync(Guid doctorId, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        DoctorRemovals.Add(doctorId);
        return Task.CompletedTask;
    }

    public Task<DoctorSearchPageDto> SearchDoctorsAsync(DoctorSearchCriteria criteria, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        LastDoctorSearchCriteria = criteria;

        var matches = _doctorSearchResults.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(criteria.Specialty))
        {
            matches = matches.Where(match =>
                string.Equals(match.Specialty, criteria.Specialty, StringComparison.OrdinalIgnoreCase));
        }

        var results = matches.ToList();
        var pageResults = results
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToList();

        return Task.FromResult(new DoctorSearchPageDto(pageResults, results.Count));
    }
}
