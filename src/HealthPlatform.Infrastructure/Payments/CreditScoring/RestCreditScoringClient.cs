using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HealthPlatform.Application.Exceptions;
using HealthPlatform.Application.Payments.CreditScoring;
using HealthPlatform.Infrastructure.Ai;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Payments.CreditScoring;

public sealed class RestCreditScoringClient(
    IHttpClientFactory httpClientFactory,
    IOptions<AiServiceOptions> options,
    ILogger<RestCreditScoringClient> logger) : ICreditScoringClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<CreditScoreResult> ScoreAsync(CreditScoreRequest request, CancellationToken ct)
    {
        var settings = options.Value;
        var client = httpClientFactory.CreateClient(RestAiServiceClient.HttpClientName);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "v1/credit-scoring/score")
        {
            Content = JsonContent.Create(
                new CreditScoreApiRequest(
                    request.PatientId,
                    request.CompletedPaymentCount,
                    request.FailedPaymentCount,
                    request.MissedInstalmentCount,
                    request.OutstandingBalanceMinorUnits,
                    request.CurrentCreditLimitMinorUnits),
                options: JsonOptions)
        };

        if (!string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            httpRequest.Headers.TryAddWithoutValidation("X-Internal-Api-Key", settings.ApiKey);
        }

        using var response = await client.SendAsync(httpRequest, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning(
                "Credit scoring AI call failed with status {StatusCode} for patient {PatientId}.",
                (int)response.StatusCode,
                request.PatientId);

            throw new DomainException(
                "CREDIT_SCORING_UNAVAILABLE",
                "The credit scoring service is temporarily unavailable.");
        }

        var payload = JsonSerializer.Deserialize<CreditScoreApiResponse>(body, JsonOptions)
            ?? throw new DomainException(
                "CREDIT_SCORING_UNAVAILABLE",
                "The credit scoring service returned an empty response.");

        return new CreditScoreResult(
            payload.PatientId,
            payload.CreditScore,
            payload.RecommendedCreditLimitMinorUnits);
    }

    private sealed record CreditScoreApiRequest(
        [property: JsonPropertyName("patient_id")] Guid PatientId,
        [property: JsonPropertyName("completed_payment_count")] int CompletedPaymentCount,
        [property: JsonPropertyName("failed_payment_count")] int FailedPaymentCount,
        [property: JsonPropertyName("missed_instalment_count")] int MissedInstalmentCount,
        [property: JsonPropertyName("outstanding_balance_minor_units")] long OutstandingBalanceMinorUnits,
        [property: JsonPropertyName("current_credit_limit_minor_units")] long CurrentCreditLimitMinorUnits);

    private sealed record CreditScoreApiResponse(
        [property: JsonPropertyName("patient_id")] Guid PatientId,
        [property: JsonPropertyName("credit_score")] int CreditScore,
        [property: JsonPropertyName("recommended_credit_limit_minor_units")] long RecommendedCreditLimitMinorUnits);
}
