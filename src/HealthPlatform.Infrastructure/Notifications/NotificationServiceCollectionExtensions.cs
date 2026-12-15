using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Notifications;
using HealthPlatform.Application.Notifications.Realtime;
using HealthPlatform.Application.Payments;
using HealthPlatform.Application.Prescriptions;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Infrastructure.Identity;
using HealthPlatform.Infrastructure.Notifications.Gateways;
using HealthPlatform.Infrastructure.Notifications.Routing;
using HealthPlatform.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HealthPlatform.Infrastructure.Notifications;

public static class NotificationServiceCollectionExtensions
{
    public static IServiceCollection AddNotificationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<NotificationChannelsOptions>(
            configuration.GetSection(NotificationChannelsOptions.SectionName));

        services.AddNotificationHttpClients();

        services.AddSingleton<IPushNotificationGateway, LoggingPushNotificationGateway>();
        services.AddSingleton<IPushNotificationGateway, FcmPushNotificationGateway>();
        services.AddSingleton<ISmsNotificationGateway, LoggingSmsNotificationGateway>();
        services.AddSingleton<ISmsNotificationGateway, TwilioSmsNotificationGateway>();
        services.AddSingleton<ISmsNotificationGateway, AfricasTalkingSmsNotificationGateway>();
        services.AddSingleton<IEmailNotificationGateway, LoggingEmailNotificationGateway>();
        services.AddSingleton<IEmailNotificationGateway, SendGridEmailNotificationGateway>();
        services.AddSingleton<IEmailNotificationGateway, SesEmailNotificationGateway>();
        services.AddSingleton<INotificationChannelGatewayResolver, NotificationChannelGatewayResolver>();
        services.AddSingleton<INotificationRealtimeNotifier, NoOpNotificationRealtimeNotifier>();
        services.AddScoped<INotificationRecipientResolver, IdentityNotificationRecipientResolver>();
        services.AddScoped<IUserRoleResolver, IdentityUserRoleResolver>();
        services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceRepository>();
        services.AddSingleton<INotificationPreferenceCache, RedisNotificationPreferenceCache>();
        services.AddScoped<INotificationPreferenceResolver, StoredNotificationPreferenceResolver>();
        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();
        services.AddScoped<ICriticalNotificationSmsFallbackRepository, CriticalNotificationSmsFallbackRepository>();
        services.AddScoped<ICriticalNotificationSmsFallbackService, CriticalNotificationSmsFallbackService>();
        services.AddSingleton<ICriticalNotificationSmsFallbackScheduler, HangfireCriticalNotificationSmsFallbackScheduler>();

        services.AddScoped<IAppointmentConfirmationNotifier, RoutingAppointmentConfirmationNotifier>();
        services.AddScoped<IAppointmentReminderNotifier, RoutingAppointmentReminderNotifier>();
        services.AddScoped<IAppointmentRescheduleNotifier, RoutingAppointmentRescheduleNotifier>();
        services.AddScoped<IPrescriptionIssuedNotifier, RoutingPrescriptionIssuedNotifier>();
        services.AddScoped<IPrescriptionCancelledNotifier, RoutingPrescriptionCancelledNotifier>();
        services.AddScoped<IDrugInteractionAlertNotifier, RoutingDrugInteractionAlertNotifier>();
        services.AddScoped<IAppointmentRatingPromptNotifier, RoutingAppointmentRatingPromptNotifier>();
        services.AddScoped<IAccountLockoutNotifier, RoutingAccountLockoutNotifier>();
        services.AddScoped<IDoctorLicenseVerificationNotifier, RoutingDoctorLicenseVerificationNotifier>();
        services.AddScoped<IPaymentFailedNotifier, RoutingPaymentFailedNotifier>();

        return services;
    }
}
