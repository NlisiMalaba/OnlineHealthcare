using HealthPlatform.Infrastructure.Http;
using Polly;

namespace HealthPlatform.Infrastructure.Payments;

/// <summary>
/// Backward-compatible alias — prefer <see cref="ExternalHttpResiliencePolicies"/>.
/// </summary>
internal static class PaymentGatewayHttpPolicies
{
    public static IAsyncPolicy<HttpResponseMessage> CreateResiliencePolicy() =>
        ExternalHttpResiliencePolicies.CreateResiliencePolicy(new ExternalHttpResilienceOptions());
}
