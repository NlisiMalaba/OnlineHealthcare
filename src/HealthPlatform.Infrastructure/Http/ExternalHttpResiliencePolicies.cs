using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using Polly;
using Polly.CircuitBreaker;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace HealthPlatform.Infrastructure.Http;

/// <summary>
/// Shared Polly resilience policies for external HTTP clients.
/// Each call to <see cref="CreateResiliencePolicy"/> returns an isolated policy graph
/// so circuits do not share state across named HttpClients.
/// </summary>
public static class ExternalHttpResiliencePolicies
{
    public static IAsyncPolicy<HttpResponseMessage> CreateResiliencePolicy(
        ExternalHttpResilienceOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var retryCount = Math.Clamp(options.RetryCount, 0, 10);
        var failureThreshold = Math.Clamp(options.CircuitBreakerFailureThreshold, 2, 100);
        var breakSeconds = Math.Clamp(options.CircuitBreakerBreakDurationSeconds, 1, 600);
        var baseDelayMs = Math.Clamp(options.RetryBaseDelayMilliseconds, 50, 5_000);

        var retry = HttpPolicyExtensions
            .HandleTransientHttpError()
            .Or<TimeoutRejectedException>()
            .WaitAndRetryAsync(
                retryCount,
                attempt => TimeSpan.FromMilliseconds(baseDelayMs * Math.Pow(2, attempt - 1)));

        var circuitBreaker = HttpPolicyExtensions
            .HandleTransientHttpError()
            .Or<TimeoutRejectedException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: failureThreshold,
                durationOfBreak: TimeSpan.FromSeconds(breakSeconds));

        // When the circuit is open, return a synthetic 503 instead of throwing so callers
        // map to degraded DTOs / DomainException (never raw unhandled 503 to API clients).
        var circuitOpenFallback = Policy<HttpResponseMessage>
            .Handle<BrokenCircuitException>()
            .FallbackAsync(_ => Task.FromResult(CreateCircuitOpenResponse()));

        // Outermost → innermost: fallback, retry, circuit breaker.
        return Policy.WrapAsync(circuitOpenFallback, retry, circuitBreaker);
    }

    public static IAsyncPolicy<HttpResponseMessage> CreateResiliencePolicy(
        IOptions<ExternalHttpResilienceOptions> options) =>
        CreateResiliencePolicy(options.Value);

    public static HttpResponseMessage CreateCircuitOpenResponse()
    {
        var response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
        {
            ReasonPhrase = "Circuit breaker open",
            Content = new StringContent(
                """{"error":{"code":"EXTERNAL_SERVICE_UNAVAILABLE","message":"Upstream dependency circuit is open."}}""")
        };
        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        response.Headers.TryAddWithoutValidation("X-Circuit-Breaker", "open");
        return response;
    }
}
