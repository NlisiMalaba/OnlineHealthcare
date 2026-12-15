using HealthPlatform.Application.Payments;

namespace HealthPlatform.Infrastructure.Payments;

public sealed class PaymentGatewaysOptions
{
    public const string SectionName = "Payments:Gateways";

    public string ActiveProvider { get; set; } = PaymentGatewayProviders.Flutterwave;

    public FlutterwaveGatewayOptions Flutterwave { get; set; } = new();
}

public abstract class GatewayOptionsBase
{
    public bool Enabled { get; set; }

    public string? SecretKey { get; set; }

    public string? WebhookSecret { get; set; }

    public int TimeoutSeconds { get; set; } = 30;
}

public sealed class FlutterwaveGatewayOptions : GatewayOptionsBase
{
    public string? PublicKey { get; set; }
}
