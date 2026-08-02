using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.Identity;
using MediatR;

namespace HealthPlatform.Application.DoctorDashboard.ExportDoctorAnalyticsReport;

public sealed class ExportDoctorAnalyticsReportQueryHandler(
    ICurrentUserAccessor currentUser,
    IDoctorRepository doctorRepository,
    IAnalyticsClient analyticsClient)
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

        var rangeLabel = $"{request.From:yyyy-MM-dd}_{request.To:yyyy-MM-dd}";

        return request.ReportType switch
        {
            DoctorAnalyticsReportType.Revenue => await ExportRevenueByPeriodAsync(
                doctor.Id, request.From, request.To, rangeLabel, ct),
            DoctorAnalyticsReportType.RevenueByConsultationType => await ExportRevenueByConsultationTypeAsync(
                doctor.Id, request.From, request.To, rangeLabel, ct),
            DoctorAnalyticsReportType.NewPatients => await ExportNewPatientsAsync(
                doctor.Id, request.From, request.To, rangeLabel, ct),
            DoctorAnalyticsReportType.ConsultationFrequency => await ExportConsultationFrequencyAsync(
                doctor.Id, request.From, request.To, rangeLabel, ct),
            _ => throw new ArgumentOutOfRangeException(nameof(request.ReportType))
        };
    }

    private async Task<DoctorAnalyticsCsvExportDto> ExportRevenueByPeriodAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        string rangeLabel,
        CancellationToken ct)
    {
        var dto = await analyticsClient.GetDoctorRevenueAsync(doctorId, from, to, ct);
        return new DoctorAnalyticsCsvExportDto(
            DoctorAnalyticsCsvSerializer.SerializeRevenueByPeriod(dto.EarningsByPeriod),
            $"doctor-revenue-{rangeLabel}.csv");
    }

    private async Task<DoctorAnalyticsCsvExportDto> ExportRevenueByConsultationTypeAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        string rangeLabel,
        CancellationToken ct)
    {
        var dto = await analyticsClient.GetDoctorRevenueAsync(doctorId, from, to, ct);
        return new DoctorAnalyticsCsvExportDto(
            DoctorAnalyticsCsvSerializer.SerializeRevenueByConsultationType(dto.EarningsByConsultationType),
            $"doctor-revenue-by-consultation-type-{rangeLabel}.csv");
    }

    private async Task<DoctorAnalyticsCsvExportDto> ExportNewPatientsAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        string rangeLabel,
        CancellationToken ct)
    {
        var dto = await analyticsClient.GetDoctorPatientsAsync(doctorId, from, to, ct);
        return new DoctorAnalyticsCsvExportDto(
            DoctorAnalyticsCsvSerializer.SerializeNewPatients(dto.NewPatientsByPeriod),
            $"doctor-new-patients-{rangeLabel}.csv");
    }

    private async Task<DoctorAnalyticsCsvExportDto> ExportConsultationFrequencyAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        string rangeLabel,
        CancellationToken ct)
    {
        var dto = await analyticsClient.GetDoctorPatientsAsync(doctorId, from, to, ct);
        return new DoctorAnalyticsCsvExportDto(
            DoctorAnalyticsCsvSerializer.SerializeConsultationFrequency(dto.ConsultationFrequency),
            $"doctor-consultation-frequency-{rangeLabel}.csv");
    }
}
