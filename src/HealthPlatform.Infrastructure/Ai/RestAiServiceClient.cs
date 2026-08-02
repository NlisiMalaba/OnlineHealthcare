using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Ai;

public sealed class RestAiServiceClient(
    IHttpClientFactory httpClientFactory,
    IOptions<AiServiceOptions> options,
    ILogger<RestAiServiceClient> logger) : IAiServiceClient
{
    public const string HttpClientName = "HealthPlatform.AI";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) }
    };

    public async Task<AiSymptomCheckResponse> AnalyzeSymptomsAsync(
        AiSymptomCheckRequest request,
        CancellationToken ct)
    {
        var settings = options.Value;
        var client = httpClientFactory.CreateClient(HttpClientName);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "v1/symptom-checker/analyze")
        {
            Content = JsonContent.Create(
                new SymptomCheckApiRequest(
                    request.PatientId,
                    request.Symptoms,
                    request.SymptomText,
                    request.VoiceTranscript,
                    request.InputModality,
                    request.Language),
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
                "AI symptom checker failed with status {StatusCode} for patient {PatientId}.",
                (int)response.StatusCode,
                request.PatientId);

            throw new DomainException(
                AiAssistantErrorCodes.AiServiceUnavailable,
                "The AI symptom checker is temporarily unavailable.");
        }

        var payload = JsonSerializer.Deserialize<SymptomCheckApiResponse>(body, JsonOptions)
            ?? throw new DomainException(
                AiAssistantErrorCodes.AiServiceUnavailable,
                "The AI symptom checker returned an empty response.");

        return new AiSymptomCheckResponse(
            payload.PossibleConditions
                .Select(condition => new PossibleConditionDto(condition.Code, condition.Name, condition.Confidence))
                .ToList(),
            payload.RecommendedSpecialists
                .Select(specialist => new RecommendedSpecialistDto(specialist.Specialty, specialist.Reason))
                .ToList(),
            payload.Disclaimer,
            payload.Language);
    }

    private sealed record SymptomCheckApiRequest(
        [property: JsonPropertyName("patient_id")] Guid PatientId,
        [property: JsonPropertyName("symptoms")] IReadOnlyList<string> Symptoms,
        [property: JsonPropertyName("symptom_text")] string? SymptomText,
        [property: JsonPropertyName("voice_transcript")] string? VoiceTranscript,
        [property: JsonPropertyName("input_modality")] AiInputModality InputModality,
        [property: JsonPropertyName("language")] string Language);

    private sealed record SymptomCheckApiResponse(
        [property: JsonPropertyName("possible_conditions")] IReadOnlyList<ConditionApiDto> PossibleConditions,
        [property: JsonPropertyName("recommended_specialists")] IReadOnlyList<SpecialistApiDto> RecommendedSpecialists,
        [property: JsonPropertyName("disclaimer")] string Disclaimer,
        [property: JsonPropertyName("language")] string Language);

    private sealed record ConditionApiDto(
        [property: JsonPropertyName("code")] string Code,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("confidence")] double Confidence);

    private sealed record SpecialistApiDto(
        [property: JsonPropertyName("specialty")] string Specialty,
        [property: JsonPropertyName("reason")] string Reason);
}
