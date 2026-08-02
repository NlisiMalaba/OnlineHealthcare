using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.ExportDoctorAnalyticsReport;

public sealed class ExportDoctorAnalyticsReportQueryHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IDoctorRevenueAnalyticsRepository revenueAnalyticsRepository,
    IDoctorPatientAnalyticsRepository patientAnalyticsRepository)
    : IRequestHandler<ExportDoctorAnalyticsReportQuery, DoctorAnalyticsCsvExportDto>
{
    public async Task<DoctorAnalyticsCsvExportDto> Handle(
        ExportDoctorAnalyticsReportQuery request,
        CancellationToken ct)
    {
        var doctor = await DoctorDashboardActorResolver.ResolveCurrentDoctorAsync(
            currentUser,
            doctorRepository,
            ct);

        var fromUtc = request.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtcExclusive = request.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rangeLabel = $"{request.From:yyyy-MM-dd}_{request.To:yyyy-MM-dd}";

        return request.ReportType switch
        {
            DoctorAnalyticsReportType.Revenue => await ExportRevenueByPeriodAsync(
                doctor.Id, fromUtc, toUtcExclusive, rangeLabel, ct),
            DoctorAnalyticsReportType.RevenueByConsultationType => await ExportRevenueByConsultationTypeAsync(
                doctor.Id, fromUtc, toUtcExclusive, rangeLabel, ct),
            DoctorAnalyticsReportType.NewPatients => await ExportNewPatientsAsync(
                doctor.Id, fromUtc, toUtcExclusive, rangeLabel, ct),
            DoctorAnalyticsReportType.ConsultationFrequency => await ExportConsultationFrequencyAsync(
                doctor.Id, fromUtc, toUtcExclusive, rangeLabel, ct),
            _ => throw new ArgumentOutOfRangeException(nameof(request.ReportType))
        };
    }

    private async Task<DoctorAnalyticsCsvExportDto> ExportRevenueByPeriodAsync(
        Guid doctorId,
        DateTime fromUtc,
        DateTime toUtcExclusive,
        string rangeLabel,
        CancellationToken ct)
    {
        var analytics = await revenueAnalyticsRepository.GetRevenueAnalyticsAsync(
            doctorId, fromUtc, toUtcExclusive, ct);
        var dto = analytics.ToRevenueAnalyticsDto(DateOnly.MinValue, DateOnly.MinValue);
        return new DoctorAnalyticsCsvExportDto(
            DoctorAnalyticsCsvSerializer.SerializeRevenueByPeriod(dto.EarningsByPeriod),
            $"doctor-revenue-{rangeLabel}.csv");
    }

    private async Task<DoctorAnalyticsCsvExportDto> ExportRevenueByConsultationTypeAsync(
        Guid doctorId,
        DateTime fromUtc,
        DateTime toUtcExclusive,
        string rangeLabel,
        CancellationToken ct)
    {
        var analytics = await revenueAnalyticsRepository.GetRevenueAnalyticsAsync(
            doctorId, fromUtc, toUtcExclusive, ct);
        var dto = analytics.ToRevenueAnalyticsDto(DateOnly.MinValue, DateOnly.MinValue);
        return new DoctorAnalyticsCsvExportDto(
            DoctorAnalyticsCsvSerializer.SerializeRevenueByConsultationType(dto.EarningsByConsultationType),
            $"doctor-revenue-by-consultation-type-{rangeLabel}.csv");
    }

    private async Task<DoctorAnalyticsCsvExportDto> ExportNewPatientsAsync(
        Guid doctorId,
        DateTime fromUtc,
        DateTime toUtcExclusive,
        string rangeLabel,
        CancellationToken ct)
    {
        var analytics = await patientAnalyticsRepository.GetPatientAnalyticsAsync(
            doctorId, fromUtc, toUtcExclusive, ct);
        var dto = analytics.ToPatientAnalyticsDto(DateOnly.MinValue, DateOnly.MinValue);
        return new DoctorAnalyticsCsvExportDto(
            DoctorAnalyticsCsvSerializer.SerializeNewPatients(dto.NewPatientsByPeriod),
            $"doctor-new-patients-{rangeLabel}.csv");
    }

    private async Task<DoctorAnalyticsCsvExportDto> ExportConsultationFrequencyAsync(
        Guid doctorId,
        DateTime fromUtc,
        DateTime toUtcExclusive,
        string rangeLabel,
        CancellationToken ct)
    {
        var analytics = await patientAnalyticsRepository.GetPatientAnalyticsAsync(
            doctorId, fromUtc, toUtcExclusive, ct);
        var dto = analytics.ToPatientAnalyticsDto(DateOnly.MinValue, DateOnly.MinValue);
        return new DoctorAnalyticsCsvExportDto(
            DoctorAnalyticsCsvSerializer.SerializeConsultationFrequency(dto.ConsultationFrequency),
            $"doctor-consultation-frequency-{rangeLabel}.csv");
    }
}
