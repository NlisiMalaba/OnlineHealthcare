using Polly.CircuitBreaker;

namespace HealthPlatform.Infrastructure.Http;

/// <summary>
/// Maps Polly open-circuit failures to degraded application outcomes (never bubble as raw 503).
/// </summary>
public static class ExternalHttpCircuitBreaker
{
    public const string ErrorCode = "EXTERNAL_SERVICE_UNAVAILABLE";

    public static bool IsOpen(Exception exception) =>
        exception is BrokenCircuitException
        || exception.InnerException is BrokenCircuitException;

    public static bool TryGetBrokenCircuit(Exception exception, out BrokenCircuitException? broken)
    {
        if (exception is BrokenCircuitException direct)
        {
            broken = direct;
            return true;
        }

        if (exception.InnerException is BrokenCircuitException nested)
        {
            broken = nested;
            return true;
        }

        broken = null;
        return false;
    }
}
