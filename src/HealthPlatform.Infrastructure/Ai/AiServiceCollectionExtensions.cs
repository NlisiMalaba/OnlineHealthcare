using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.Payments.CreditScoring;
using HealthPlatform.Infrastructure.Payments;
using HealthPlatform.Infrastructure.Payments.CreditScoring;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HealthPlatform.Infrastructure.Ai;

public static class AiServiceCollectionExtensions
{
    public static IServiceCollection AddAiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AiServiceOptions>(configuration.GetSection(AiServiceOptions.SectionName));

        var options = configuration.GetSection(AiServiceOptions.SectionName).Get<AiServiceOptions>()
            ?? new AiServiceOptions();

        if (!string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            services.AddHttpClient(
                    RestAiServiceClient.HttpClientName,
                    client =>
                    {
                        client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
                        client.Timeout = TimeSpan.FromSeconds(
                            options.TimeoutSeconds <= 0 ? 15 : options.TimeoutSeconds);
                    })
                .AddPolicyHandler(PaymentGatewayHttpPolicies.CreateResiliencePolicy());

            services.AddSingleton<IAiServiceClient, RestAiServiceClient>();
            services.AddSingleton<ICreditScoringClient, RestCreditScoringClient>();
        }
        else
        {
            services.AddSingleton<IAiServiceClient, FallbackAiServiceClient>();
            services.AddSingleton<ICreditScoringClient, FallbackCreditScoringClient>();
        }

        return services;
    }
}
