using System.Net.Http.Headers;
using System.Text;
using HealthPlatform.Application.Notifications;
using HealthPlatform.Infrastructure.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Notifications.Gateways;

/// <summary>
/// Twilio Programmable SMS via HTTP (circuit-breaker protected named client).
/// </summary>
public sealed class TwilioSmsNotificationGateway(
    IHttpClientFactory httpClientFactory,
    IOptions<NotificationChannelsOptions> options,
    ILogger<TwilioSmsNotificationGateway> logger) : ISmsNotificationGateway
{
    private readonly TwilioSmsOptions _options = options.Value.Sms.Twilio;

    public string Provider => NotificationChannelProviders.Twilio;

    public bool IsConfigured =>
        _options.Enabled
        && !string.IsNullOrWhiteSpace(_options.AccountSid)
        && !string.IsNullOrWhiteSpace(_options.AuthToken)
        && !string.IsNullOrWhiteSpace(_options.FromNumber);

    public async Task<bool> TrySendAsync(SmsNotificationDeliveryRequest request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(request.Recipient.PhoneNumberE164))
        {
            return false;
        }

        if (!IsConfigured)
        {
            logger.LogInformation(
                "Twilio SMS not fully configured; treating as dry-run success for event {EventType}, user {UserId}.",
                request.EventType,
                request.Recipient.UserId);
            return true;
        }

        var client = httpClientFactory.CreateClient(NotificationHttpClientServiceCollectionExtensions.TwilioSmsClientName);
        var path = $"2010-04-01/Accounts/{_options.AccountSid}/Messages.json";
        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["To"] = request.Recipient.PhoneNumberE164!,
            ["From"] = _options.FromNumber!,
            ["Body"] = request.Content.Body
        });

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, path) { Content = content };
        var credentials = Convert.ToBase64String(
            Encoding.ASCII.GetBytes($"{_options.AccountSid}:{_options.AuthToken}"));
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        using var response = await client.SendAsync(httpRequest, ct);
        if (response.Headers.Contains("X-Circuit-Breaker")
            || response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
        {
            logger.LogWarning(
                "Twilio SMS circuit open or upstream unavailable for event {EventType}.",
                request.EventType);
            return false;
        }

        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning(
                "Twilio SMS failed with status {StatusCode} for event {EventType}.",
                (int)response.StatusCode,
                request.EventType);
            return false;
        }

        return true;
    }
}
