using HealthPlatform.Infrastructure.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Notifications;

public static class NotificationHttpClientServiceCollectionExtensions
{
    public const string TwilioSmsClientName = "Twilio.Sms";
    public const string AfricasTalkingSmsClientName = "AfricasTalking.Sms";
    public const string SendGridEmailClientName = "SendGrid.Email";

    /// <summary>
    /// Registers named HttpClients for Twilio / Africa's Talking / SendGrid with Polly circuit breakers.
    /// </summary>
    public static IServiceCollection AddNotificationHttpClients(this IServiceCollection services)
    {
        services.AddHttpClient(TwilioSmsClientName, (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<NotificationChannelsOptions>>().Value.Sms.Twilio;
                client.BaseAddress = new Uri("https://api.twilio.com/");
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds <= 0 ? 30 : options.TimeoutSeconds);
            })
            .AddExternalResilienceHandler();

        services.AddHttpClient(AfricasTalkingSmsClientName, (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<NotificationChannelsOptions>>().Value.Sms.AfricasTalking;
                client.BaseAddress = new Uri("https://api.africastalking.com/");
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds <= 0 ? 30 : options.TimeoutSeconds);
            })
            .AddExternalResilienceHandler();

        services.AddHttpClient(SendGridEmailClientName, (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<NotificationChannelsOptions>>().Value.Email.SendGrid;
                client.BaseAddress = new Uri("https://api.sendgrid.com/");
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds <= 0 ? 30 : options.TimeoutSeconds);
            })
            .AddExternalResilienceHandler();

        return services;
    }
}
