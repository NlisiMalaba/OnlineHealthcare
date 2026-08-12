namespace HealthPlatform.Infrastructure.Http;

/// <summary>
/// Polly retry + circuit-breaker settings for outbound HTTP integrations
/// (payment gateways, AI, insurers, Twilio/notification providers).
/// </summary>
public sealed class ExternalHttpResilienceOptions
{
    public const string SectionName = "Http:Resilience";

    /// <summary>Transient-fault retries before giving up (exponential backoff).</summary>
    public int RetryCount { get; set; } = 3;

    /// <summary>Consecutive handled failures that open the circuit.</summary>
    public int CircuitBreakerFailureThreshold { get; set; } = 5;

    /// <summary>How long the circuit stays open before half-open probes.</summary>
    public int CircuitBreakerBreakDurationSeconds { get; set; } = 30;

    /// <summary>Base delay in milliseconds for retry attempt 1 (doubles each attempt).</summary>
    public int RetryBaseDelayMilliseconds { get; set; } = 200;
}
