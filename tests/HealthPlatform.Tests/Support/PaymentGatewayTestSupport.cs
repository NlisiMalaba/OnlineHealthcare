using HealthPlatform.Infrastructure.Payments;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Tests.Support;

internal static class PaymentGatewayTestSupport
{
    public static PaymentGatewaysOptions CreateDefaultOptions() => new();

    public static IOptions<PaymentGatewaysOptions> CreateOptions() =>
        Options.Create(CreateDefaultOptions());

    public static FlutterwavePaymentGateway CreateFlutterwaveGateway() =>
        new(new DefaultHttpClientFactory(), CreateOptions(), NullLogger<FlutterwavePaymentGateway>.Instance);

    private sealed class DefaultHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }
}
