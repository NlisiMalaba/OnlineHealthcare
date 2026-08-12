using HealthPlatform.Application.Payments;
using HealthPlatform.Infrastructure.Jobs;
using Microsoft.Extensions.DependencyInjection;

namespace HealthPlatform.Infrastructure.Payments;

public static class PaymentCompletionServiceCollectionExtensions
{
    public static IServiceCollection AddPaymentCompletionServices(this IServiceCollection services)
    {
        services.AddScoped<IPaymentRepository, Persistence.Repositories.PaymentRepository>();
        services.AddSingleton<IPaymentReceiptGenerator, TextPaymentReceiptGenerator>();
        services.AddScoped<IPaymentCompletionService, PaymentCompletionService>();
        services.AddScoped<IPaymentFailureService, PaymentFailureService>();
        services.AddScoped<IPaymentFailureCompensationService, PaymentFailureCompensationService>();
        services.AddSingleton<IPaymentFailureCompensationScheduler, HangfirePaymentFailureCompensationScheduler>();
        services.AddTransient<PaymentFailureCompensationJob>();
        return services;
    }
}
