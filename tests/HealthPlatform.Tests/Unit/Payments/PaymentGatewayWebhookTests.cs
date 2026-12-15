using HealthPlatform.Application.Payments;
using HealthPlatform.Tests.Support;
using Xunit;

namespace HealthPlatform.Tests.Unit.Payments;

public sealed class PaymentGatewayWebhookTests
{
    [Fact]
    public async Task Flutterwave_dev_webhook_parses_successful_charge()
    {
        var gateway = PaymentGatewayTestSupport.CreateFlutterwaveGateway();
        var appointmentId = Guid.CreateVersion7();
        var rawBody = $$"""
            {
              "event": "charge.completed",
              "data": {
                "id": 12345,
                "status": "successful",
                "amount": 25.00,
                "currency": "USD",
                "flw_ref": "FLW-REF-1",
                "meta": {
                  "appointment_id": "{{appointmentId}}"
                }
              }
            }
            """;

        var result = await gateway.ParseWebhookAsync(
            new PaymentWebhookParseRequestDto(
                rawBody,
                new Dictionary<string, string> { ["verif-hash"] = "dev:test" }),
            CancellationToken.None);

        Assert.True(result.SignatureValid);
        Assert.Equal("12345", result.EventId);
        Assert.Equal(PaymentWebhookEventStatus.Completed, result.Status);
        Assert.Equal(2500, result.AmountMinorUnits);
        Assert.Equal(appointmentId, result.AppointmentId);
    }

    [Fact]
    public async Task Flutterwave_dev_webhook_parses_failed_charge_with_appointment_metadata()
    {
        var gateway = PaymentGatewayTestSupport.CreateFlutterwaveGateway();
        var appointmentId = Guid.CreateVersion7();
        var rawBody = $$"""
            {
              "event": "charge.completed",
              "data": {
                "id": 999,
                "status": "failed",
                "currency": "USD",
                "flw_ref": "FLW-FAILED",
                "meta": {
                  "appointment_id": "{{appointmentId}}"
                }
              }
            }
            """;

        var result = await gateway.ParseWebhookAsync(
            new PaymentWebhookParseRequestDto(
                rawBody,
                new Dictionary<string, string> { ["verif-hash"] = "dev:test" }),
            CancellationToken.None);

        Assert.True(result.SignatureValid);
        Assert.Equal(PaymentWebhookEventStatus.Failed, result.Status);
        Assert.Equal(appointmentId, result.AppointmentId);
        Assert.Null(result.MedicationOrderId);
    }

    [Fact]
    public async Task Flutterwave_create_payment_intent_returns_development_reference_when_not_configured()
    {
        var gateway = PaymentGatewayTestSupport.CreateFlutterwaveGateway();

        var result = await gateway.CreatePaymentIntentAsync(
            new CreatePaymentIntentRequestDto(
                "USD",
                2500,
                "patient@example.com",
                "Consultation fee",
                "idem-123",
                new Dictionary<string, string> { [PaymentMetadataKeys.AppointmentId] = Guid.CreateVersion7().ToString() }),
            CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.StartsWith("dev_flw_", result.ProviderPaymentId);
        Assert.StartsWith("https://checkout.flutterwave.com/dev/", result.ClientSecret);
    }
}
