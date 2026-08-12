using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Http;

public static class ExternalHttpResilienceServiceCollectionExtensions
{
    public static IServiceCollection AddExternalHttpResilience(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<ExternalHttpResilienceOptions>()
            .Bind(configuration.GetSection(ExternalHttpResilienceOptions.SectionName))
            .Validate(
                options => options.RetryCount is >= 0 and <= 10,
                $"{ExternalHttpResilienceOptions.SectionName}:RetryCount must be between 0 and 10.")
            .Validate(
                options => options.CircuitBreakerFailureThreshold is >= 2 and <= 100,
                $"{ExternalHttpResilienceOptions.SectionName}:CircuitBreakerFailureThreshold must be between 2 and 100.")
            .Validate(
                options => options.CircuitBreakerBreakDurationSeconds is >= 1 and <= 600,
                $"{ExternalHttpResilienceOptions.SectionName}:CircuitBreakerBreakDurationSeconds must be between 1 and 600.")
            .ValidateOnStart();

        return services;
    }

    /// <summary>
    /// Attaches an isolated retry + circuit-breaker policy to a named HttpClient registration.
    /// </summary>
    public static IHttpClientBuilder AddExternalResilienceHandler(this IHttpClientBuilder builder) =>
        builder.AddPolicyHandler((serviceProvider, _) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<ExternalHttpResilienceOptions>>();
            return ExternalHttpResiliencePolicies.CreateResiliencePolicy(options);
        });
}
