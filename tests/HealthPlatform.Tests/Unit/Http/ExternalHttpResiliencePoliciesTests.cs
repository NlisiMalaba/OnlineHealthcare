using System.Net;
using HealthPlatform.Infrastructure.Http;
using Polly;
using Polly.CircuitBreaker;
using Xunit;

namespace HealthPlatform.Tests.Unit.Http;

public sealed class ExternalHttpResiliencePoliciesTests
{
    [Fact]
    public async Task CreateResiliencePolicy_returns_503_fallback_when_circuit_is_open()
    {
        var options = new ExternalHttpResilienceOptions
        {
            RetryCount = 0,
            CircuitBreakerFailureThreshold = 2,
            CircuitBreakerBreakDurationSeconds = 60,
            RetryBaseDelayMilliseconds = 50
        };

        var policy = ExternalHttpResiliencePolicies.CreateResiliencePolicy(options);

        // Trip the circuit with two transient failures.
        for (var i = 0; i < 2; i++)
        {
            await policy.ExecuteAsync(() =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        }

        var response = await policy.ExecuteAsync(() =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.True(response.Headers.Contains("X-Circuit-Breaker"));
        Assert.Equal("open", response.Headers.GetValues("X-Circuit-Breaker").Single());
    }

    [Fact]
    public async Task CreateCircuitOpenResponse_uses_external_service_unavailable_payload()
    {
        using var response = ExternalHttpResiliencePolicies.CreateCircuitOpenResponse();
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Contains(
            ExternalHttpCircuitBreaker.ErrorCode,
            await response.Content.ReadAsStringAsync(),
            StringComparison.Ordinal);
    }
}

public sealed class ExternalHttpCircuitBreakerTests
{
    [Fact]
    public void IsOpen_detects_broken_circuit_exception()
    {
        var broken = new BrokenCircuitException("open");
        Assert.True(ExternalHttpCircuitBreaker.IsOpen(broken));
        Assert.True(ExternalHttpCircuitBreaker.IsOpen(new InvalidOperationException("wrap", broken)));
        Assert.False(ExternalHttpCircuitBreaker.IsOpen(new InvalidOperationException("other")));
    }
}

public sealed class ExternalHttpResilienceOptionsValidationTests
{
    [Fact]
    public void Default_options_match_platform_baseline()
    {
        var options = new ExternalHttpResilienceOptions();
        Assert.Equal(3, options.RetryCount);
        Assert.Equal(5, options.CircuitBreakerFailureThreshold);
        Assert.Equal(30, options.CircuitBreakerBreakDurationSeconds);
    }
}
