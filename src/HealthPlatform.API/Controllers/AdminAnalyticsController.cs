using HealthPlatform.Application.Admin.Analytics;
using HealthPlatform.Application.Admin.Analytics.ExportAdminAnalyticsReport;
using HealthPlatform.Application.Security;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthPlatform.API.Controllers;

[ApiController]
[Route("api/v1/admin/analytics")]
[Authorize(Policy = AuthorizationPolicies.Admin)]
public sealed class AdminAnalyticsController(ISender sender) : ControllerBase
{
    [HttpGet("export")]
    [Produces("text/csv")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportAsync(
        [FromQuery] string reportType,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken ct)
    {
        if (!TryParseReportType(reportType, out var parsedType))
        {
            return ValidationProblem(
                detail: "reportType must be consultationVolumes, revenue, userGrowth, or geographicDistribution.");
        }

        var export = await sender.Send(new ExportAdminAnalyticsReportQuery(parsedType, from, to), ct);
        return File(export.Content, export.ContentType, export.FileName);
    }

    private static bool TryParseReportType(string? value, out AdminAnalyticsReportType reportType)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "consultationvolumes":
            case "consultation_volumes":
            case "consultation-volumes":
                reportType = AdminAnalyticsReportType.ConsultationVolumes;
                return true;
            case "revenue":
                reportType = AdminAnalyticsReportType.Revenue;
                return true;
            case "usergrowth":
            case "user_growth":
            case "user-growth":
                reportType = AdminAnalyticsReportType.UserGrowth;
                return true;
            case "geographicdistribution":
            case "geographic_distribution":
            case "geographic-distribution":
                reportType = AdminAnalyticsReportType.GeographicDistribution;
                return true;
            default:
                reportType = default;
                return false;
        }
    }
}
