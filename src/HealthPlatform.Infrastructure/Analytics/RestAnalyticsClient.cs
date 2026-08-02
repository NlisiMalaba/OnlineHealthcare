using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HealthPlatform.Application.Admin.Analytics;
using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Infrastructure.Ai;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Analytics;

public sealed class RestAnalyticsClient(
    IHttpClientFactory httpClientFactory,
    IOptions<AiServiceOptions> options,
    ILogger<RestAnalyticsClient> logger) : IAnalyticsClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Task<IReadOnlyList<ConsultationVolumeRow>> GetConsultationVolumesAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct) =>
        PostRowsAsync<ConsultationVolumesApiResponse, ConsultationVolumeRow>(
            "v1/analytics/consultation-volumes",
            new DateRangeApiRequest(from, to, null),
            response => response.Rows.Select(row => new ConsultationVolumeRow(
                row.PeriodDate,
                row.Status,
                row.ConsultationType,
                row.AppointmentType,
                row.AppointmentCount)).ToList(),
            ct);

    public Task<IReadOnlyList<RevenueRow>> GetRevenueAsync(
        DateOnly from,
        DateOnly to,
        Guid? doctorId,
        CancellationToken ct) =>
        PostRowsAsync<RevenueApiResponse, RevenueRow>(
            "v1/analytics/revenue",
            new DateRangeApiRequest(from, to, doctorId),
            response => response.Rows.Select(row => new RevenueRow(
                row.PeriodDate,
                row.Currency,
                row.CompletedTransactionCount,
                row.TotalAmountMinorUnits)).ToList(),
            ct);

    public Task<IReadOnlyList<UserGrowthRow>> GetUserGrowthAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct) =>
        PostRowsAsync<UserGrowthApiResponse, UserGrowthRow>(
            "v1/analytics/user-growth",
            new DateRangeApiRequest(from, to, null),
            response => response.Rows.Select(row => new UserGrowthRow(
                row.PeriodDate,
                row.EntityType,
                row.RegistrationsCount)).ToList(),
            ct);

    public Task<IReadOnlyList<GeographicDistributionRow>> GetGeographicDistributionAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken ct) =>
        PostRowsAsync<GeographicApiResponse, GeographicDistributionRow>(
            "v1/analytics/geographic-distribution",
            new DateRangeApiRequest(from, to, null),
            response => response.Rows.Select(row => new GeographicDistributionRow(
                row.EntityType,
                row.EntityId,
                row.Name,
                row.Address,
                row.Latitude,
                row.Longitude,
                row.CompletedConsultationsInRange)).ToList(),
            ct);

    public async Task<DoctorRevenueAnalyticsDto> GetDoctorRevenueAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        CancellationToken ct)
    {
        var payload = await PostAsync<DoctorRevenueApiResponse>(
            "v1/analytics/doctor/revenue",
            new DoctorScopedApiRequest(doctorId, from, to),
            ct);

        return new DoctorRevenueAnalyticsDto(
            payload.FromDate,
            payload.ToDate,
            payload.TotalEarnings.Select(row => new DoctorCurrencyEarningsDto(
                row.Currency,
                row.TotalAmountMinorUnits,
                row.CompletedPaymentCount)).ToList(),
            payload.EarningsByPeriod.Select(row => new DoctorPeriodEarningsDto(
                row.PeriodDate,
                row.Currency,
                row.TotalAmountMinorUnits,
                row.CompletedPaymentCount)).ToList(),
            payload.EarningsByConsultationType.Select(row => new DoctorConsultationTypeEarningsDto(
                row.ConsultationType,
                row.Currency,
                row.TotalAmountMinorUnits,
                row.CompletedPaymentCount)).ToList());
    }

    public async Task<DoctorPatientAnalyticsDto> GetDoctorPatientsAsync(
        Guid doctorId,
        DateOnly from,
        DateOnly to,
        CancellationToken ct)
    {
        var payload = await PostAsync<DoctorPatientsApiResponse>(
            "v1/analytics/doctor/patients",
            new DoctorScopedApiRequest(doctorId, from, to),
            ct);

        return new DoctorPatientAnalyticsDto(
            payload.FromDate,
            payload.ToDate,
            payload.TotalActivePatients,
            payload.NewPatientsByPeriod.Select(row => new DoctorNewPatientsByPeriodDto(
                row.PeriodDate,
                row.NewPatientCount)).ToList(),
            payload.ConsultationFrequency.Select(row => new DoctorConsultationFrequencyDto(
                row.PeriodDate,
                row.ConsultationCount)).ToList());
    }

    private async Task<IReadOnlyList<TRow>> PostRowsAsync<TResponse, TRow>(
        string path,
        object body,
        Func<TResponse, IReadOnlyList<TRow>> map,
        CancellationToken ct)
    {
        var payload = await PostAsync<TResponse>(path, body, ct);
        return map(payload);
    }

    private async Task<T> PostAsync<T>(string path, object body, CancellationToken ct)
    {
        var settings = options.Value;
        var client = httpClientFactory.CreateClient(RestAiServiceClient.HttpClientName);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(body, options: JsonOptions)
        };

        if (!string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            httpRequest.Headers.TryAddWithoutValidation("X-Internal-Api-Key", settings.ApiKey);
        }

        using var response = await client.SendAsync(httpRequest, ct);
        var responseBody = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning(
                "Analytics AI call to {Path} failed with status {StatusCode}.",
                path,
                (int)response.StatusCode);

            throw new DomainException(
                "ANALYTICS_UNAVAILABLE",
                "The analytics service is temporarily unavailable.");
        }

        return JsonSerializer.Deserialize<T>(responseBody, JsonOptions)
            ?? throw new DomainException(
                "ANALYTICS_UNAVAILABLE",
                "The analytics service returned an empty response.");
    }

    private sealed record DateRangeApiRequest(
        [property: JsonPropertyName("from_date")] DateOnly FromDate,
        [property: JsonPropertyName("to_date")] DateOnly ToDate,
        [property: JsonPropertyName("doctor_id")] Guid? DoctorId);

    private sealed record DoctorScopedApiRequest(
        [property: JsonPropertyName("doctor_id")] Guid DoctorId,
        [property: JsonPropertyName("from_date")] DateOnly FromDate,
        [property: JsonPropertyName("to_date")] DateOnly ToDate);

    private sealed record ConsultationVolumesApiResponse(
        [property: JsonPropertyName("rows")] List<ConsultationVolumeApiRow> Rows);

    private sealed record ConsultationVolumeApiRow(
        [property: JsonPropertyName("period_date")] DateOnly PeriodDate,
        [property: JsonPropertyName("status")] string Status,
        [property: JsonPropertyName("consultation_type")] string ConsultationType,
        [property: JsonPropertyName("appointment_type")] string AppointmentType,
        [property: JsonPropertyName("appointment_count")] int AppointmentCount);

    private sealed record RevenueApiResponse(
        [property: JsonPropertyName("rows")] List<RevenueApiRow> Rows);

    private sealed record RevenueApiRow(
        [property: JsonPropertyName("period_date")] DateOnly PeriodDate,
        [property: JsonPropertyName("currency")] string Currency,
        [property: JsonPropertyName("completed_transaction_count")] int CompletedTransactionCount,
        [property: JsonPropertyName("total_amount_minor_units")] long TotalAmountMinorUnits);

    private sealed record UserGrowthApiResponse(
        [property: JsonPropertyName("rows")] List<UserGrowthApiRow> Rows);

    private sealed record UserGrowthApiRow(
        [property: JsonPropertyName("period_date")] DateOnly PeriodDate,
        [property: JsonPropertyName("entity_type")] string EntityType,
        [property: JsonPropertyName("registrations_count")] int RegistrationsCount);

    private sealed record GeographicApiResponse(
        [property: JsonPropertyName("rows")] List<GeographicApiRow> Rows);

    private sealed record GeographicApiRow(
        [property: JsonPropertyName("entity_type")] string EntityType,
        [property: JsonPropertyName("entity_id")] Guid EntityId,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("address")] string Address,
        [property: JsonPropertyName("latitude")] double? Latitude,
        [property: JsonPropertyName("longitude")] double? Longitude,
        [property: JsonPropertyName("completed_consultations_in_range")] int CompletedConsultationsInRange);

    private sealed record DoctorRevenueApiResponse(
        [property: JsonPropertyName("doctor_id")] Guid DoctorId,
        [property: JsonPropertyName("from_date")] DateOnly FromDate,
        [property: JsonPropertyName("to_date")] DateOnly ToDate,
        [property: JsonPropertyName("total_earnings")] List<DoctorCurrencyApiRow> TotalEarnings,
        [property: JsonPropertyName("earnings_by_period")] List<DoctorPeriodApiRow> EarningsByPeriod,
        [property: JsonPropertyName("earnings_by_consultation_type")] List<DoctorTypeApiRow> EarningsByConsultationType);

    private sealed record DoctorCurrencyApiRow(
        [property: JsonPropertyName("currency")] string Currency,
        [property: JsonPropertyName("total_amount_minor_units")] long TotalAmountMinorUnits,
        [property: JsonPropertyName("completed_payment_count")] int CompletedPaymentCount);

    private sealed record DoctorPeriodApiRow(
        [property: JsonPropertyName("period_date")] DateOnly PeriodDate,
        [property: JsonPropertyName("currency")] string Currency,
        [property: JsonPropertyName("total_amount_minor_units")] long TotalAmountMinorUnits,
        [property: JsonPropertyName("completed_payment_count")] int CompletedPaymentCount);

    private sealed record DoctorTypeApiRow(
        [property: JsonPropertyName("consultation_type")] string ConsultationType,
        [property: JsonPropertyName("currency")] string Currency,
        [property: JsonPropertyName("total_amount_minor_units")] long TotalAmountMinorUnits,
        [property: JsonPropertyName("completed_payment_count")] int CompletedPaymentCount);

    private sealed record DoctorPatientsApiResponse(
        [property: JsonPropertyName("doctor_id")] Guid DoctorId,
        [property: JsonPropertyName("from_date")] DateOnly FromDate,
        [property: JsonPropertyName("to_date")] DateOnly ToDate,
        [property: JsonPropertyName("total_active_patients")] int TotalActivePatients,
        [property: JsonPropertyName("new_patients_by_period")] List<DoctorNewPatientsApiRow> NewPatientsByPeriod,
        [property: JsonPropertyName("consultation_frequency")] List<DoctorFrequencyApiRow> ConsultationFrequency);

    private sealed record DoctorNewPatientsApiRow(
        [property: JsonPropertyName("period_date")] DateOnly PeriodDate,
        [property: JsonPropertyName("new_patient_count")] int NewPatientCount);

    private sealed record DoctorFrequencyApiRow(
        [property: JsonPropertyName("period_date")] DateOnly PeriodDate,
        [property: JsonPropertyName("consultation_count")] int ConsultationCount);
}
