using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.ExportDoctorAnalyticsReport;
using HealthPlatform.Application.DoctorDashboard.GetDoctorDashboard;
using HealthPlatform.Application.DoctorDashboard.GetDoctorPatientAnalytics;
using HealthPlatform.Application.DoctorDashboard.GetDoctorRevenueAnalytics;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/doctor/dashboard")]
[Authorize(Policy = AuthorizationPolicies.Doctor)]
public sealed class DoctorDashboardController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(DoctorDashboardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorDashboardDto>> GetDashboardAsync(CancellationToken ct) =>
        Ok(await sender.Send(new GetDoctorDashboardQuery(), ct));

    [HttpGet("revenue")]
    [ProducesResponseType(typeof(DoctorRevenueAnalyticsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorRevenueAnalyticsDto>> GetRevenueAnalyticsAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken ct) =>
        Ok(await sender.Send(new GetDoctorRevenueAnalyticsQuery(from, to), ct));

    [HttpGet("patients")]
    [ProducesResponseType(typeof(DoctorPatientAnalyticsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorPatientAnalyticsDto>> GetPatientAnalyticsAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken ct) =>
        Ok(await sender.Send(new GetDoctorPatientAnalyticsQuery(from, to), ct));

    [HttpGet("analytics/export")]
    [Produces("text/csv")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportAnalyticsAsync(
        [FromQuery] string reportType,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken ct)
    {
        if (!TryParseReportType(reportType, out var parsedType))
        {
            return ValidationProblem(
                detail: "reportType must be revenue, revenueByConsultationType, newPatients, or consultationFrequency.");
        }

        var export = await sender.Send(new ExportDoctorAnalyticsReportQuery(parsedType, from, to), ct);
        return File(export.Content, export.ContentType, export.FileName);
    }

    private static bool TryParseReportType(string? value, out DoctorAnalyticsReportType reportType)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "revenue":
                reportType = DoctorAnalyticsReportType.Revenue;
                return true;
            case "revenuebyconsultationtype":
            case "revenue_by_consultation_type":
            case "revenue-by-consultation-type":
                reportType = DoctorAnalyticsReportType.RevenueByConsultationType;
                return true;
            case "newpatients":
            case "new_patients":
            case "new-patients":
                reportType = DoctorAnalyticsReportType.NewPatients;
                return true;
            case "consultationfrequency":
            case "consultation_frequency":
            case "consultation-frequency":
                reportType = DoctorAnalyticsReportType.ConsultationFrequency;
                return true;
            default:
                reportType = default;
                return false;
        }
    }
}
