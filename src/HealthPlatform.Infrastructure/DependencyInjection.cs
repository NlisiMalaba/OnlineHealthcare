using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Auth;
using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Identity.Erasure;
using HealthPlatform.Application.Admin.Accounts;
using HealthPlatform.Application.Admin.Analytics;
using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Application.Admin.Dashboard;
using HealthPlatform.Application.Admin.LicenseVerifications;
using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Infrastructure.DoctorDashboard;
using HealthPlatform.Application.Prescriptions;
using HealthPlatform.Application.Prescriptions.DrugInteractions;
using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.Storage;
using HealthPlatform.Infrastructure.Storage;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Search;
using HealthPlatform.Application.Security;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Infrastructure.Analytics;
using HealthPlatform.Infrastructure.Audit;
using HealthPlatform.Infrastructure.Auth;
using HealthPlatform.Application.Telemedicine;
using HealthPlatform.Infrastructure.Appointments;
using HealthPlatform.Infrastructure.Telemedicine;
using HealthPlatform.Infrastructure.Prescriptions;
using HealthPlatform.Infrastructure.HealthRecords;
using HealthPlatform.Infrastructure.Hosting;
using HealthPlatform.Infrastructure.Http;
using HealthPlatform.Infrastructure.Admin;
using HealthPlatform.Infrastructure.Identity;
using HealthPlatform.Infrastructure.MongoDb;
using HealthPlatform.Infrastructure.Notifications;
using HealthPlatform.Infrastructure.Jobs;
using HealthPlatform.Infrastructure.Outbox;
using HealthPlatform.Infrastructure.Payments;
using HealthPlatform.Infrastructure.Persistence;
using HealthPlatform.Infrastructure.Persistence.Interceptors;
using HealthPlatform.Infrastructure.Persistence.Repositories;
using HealthPlatform.Infrastructure.Search;
using HealthPlatform.Infrastructure.Security;
using HealthPlatform.Infrastructure.Ratings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace HealthPlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataResidency(configuration);
        services.AddExternalHttpResilience(configuration);
        services.Configure<PatientErasureOptions>(
            configuration.GetSection(PatientErasureOptions.SectionName));
        services.AddSingleton<IAtRestEncryption, Aes256AtRestEncryption>();
        services.AddPaymentGateways(configuration);
        services.AddPaymentCompletionServices();
        services.AddScoped<IOutboxDomainEventDispatcher, OutboxDomainEventDispatcher>();
        services.AddHealthPlatformMongoDb(configuration);
        services.AddHealthRecordServices();
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<IAccountLockoutService, AccountLockoutService>();
        services.AddNotificationServices(configuration);
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<AuditLogImmutabilityInterceptor>();

        var redis = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrWhiteSpace(redis))
        {
            services.AddStackExchangeRedisCache(options => options.Configuration = redis);
            services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redis));
            services.AddSingleton<ISlotHoldService, RedisSlotHoldService>();
        }
        else
        {
            services.AddDistributedMemoryCache();
            services.AddSingleton<ISlotHoldService, InMemorySlotHoldService>();
        }

        var postgres = configuration.GetConnectionString("DefaultConnection");
        var useInMemoryDatabase = configuration.GetValue("Testing:UseInMemoryDatabase", false);
        if (!useInMemoryDatabase && string.IsNullOrWhiteSpace(postgres))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is required for Identity. " +
                "Copy src/HealthPlatform.API/appsettings.Development.json.example to appsettings.Development.json " +
                "and start the local stack with `docker compose up -d`.");
        }

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetRequiredService<AuditLogImmutabilityInterceptor>());

            if (useInMemoryDatabase)
            {
                options.UseInMemoryDatabase(
                    configuration["Testing:InMemoryDatabaseName"] ?? "HealthPlatform.Tests");
            }
            else
            {
                options.UseNpgsql(postgres!);
            }
        });

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<DeviceLoginOptions>(configuration.GetSection(DeviceLoginOptions.SectionName));
        services.Configure<SocialIdentityVerifierOptions>(
            configuration.GetSection(SocialIdentityVerifierOptions.SectionName));
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IUserDeviceFingerprintRepository, UserDeviceFingerprintRepository>();
        services.AddScoped<IDeviceLoginVerificationRepository, DeviceLoginVerificationRepository>();
        services.AddSingleton<IDeviceLoginOtpNotifier, LoggingDeviceLoginOtpNotifier>();
        services.AddScoped<IAuthLoginWorkflow, AuthLoginWorkflow>();
        services.AddSingleton<IMfaSmsSender, LoggingMfaSmsSender>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IPatientErasureRetentionEvaluator, PatientErasureRetentionEvaluator>();
        services.AddScoped<IPatientIdentityAnonymizer, PatientIdentityAnonymizer>();
        services.AddScoped<IHealthRecordRepository, HealthRecordRepository>();
        services.AddScoped<IHealthRecordAccessRepository, HealthRecordAccessRepository>();
        services.AddScoped<IHealthRecordAccessGuard, HealthRecordAccessGuard>();
        services.AddScoped<IHealthRecordAccessAuditService, HealthRecordAccessAuditService>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IAuditContextAccessor, HttpAuditContextAccessor>();
        services.AddSingleton<IAuditLogShippingScheduler, HangfireAuditLogShippingScheduler>();
        services.AddTransient<AuditLogShippingJob>();
        services.AddScoped<IPatientRegistrationWorkflow, PatientRegistrationWorkflow>();
        services.AddScoped<IPatientProfileUpdateWorkflow, PatientProfileUpdateWorkflow>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentCompletionService, AppointmentCompletionService>();
        services.Configure<RtcOptions>(configuration.GetSection(RtcOptions.SectionName));
        services.AddSingleton<IRtcProviderResolver, ConfigurableRtcProviderResolver>();
        services.AddSingleton<IRtcTokenService, RtcTokenService>();
        services.AddScoped<ITelemedicineSessionRepository, TelemedicineSessionRepository>();
        services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();
        services.AddScoped<IDoctorDashboardRepository, DoctorDashboardRepository>();
        services.AddScoped<IDoctorRevenueAnalyticsRepository, DoctorRevenueAnalyticsRepository>();
        services.AddScoped<IDoctorPatientAnalyticsRepository, DoctorPatientAnalyticsRepository>();
        services.AddSingleton<IDoctorDashboardCache, RedisDoctorDashboardCache>();
        services.AddScoped<IAdminDashboardRepository, AdminDashboardRepository>();
        services.AddScoped<IAdminAnalyticsReportRepository, AdminAnalyticsReportRepository>();
        services.AddScoped<IAdminAccountReadRepository, AdminAccountReadRepository>();
        services.AddScoped<IAdminLicenseVerificationQueueReadRepository, AdminLicenseVerificationQueueReadRepository>();
        services.AddScoped<IPlatformConfigurationRepository, PlatformConfigurationRepository>();
        services.AddScoped<IPlatformConfigurationProvider, PlatformConfigurationProvider>();
        services.AddScoped<IUserLoginAccessService, UserLoginAccessService>();
        services.AddScoped<IDoctorReviewRepository, DoctorReviewRepository>();
        services.AddScoped<IDoctorRatingRecalculationService, DoctorRatingRecalculationService>();
        services.AddSingleton<IDoctorRatingRecalculationScheduler, HangfireDoctorRatingRecalculationScheduler>();
        services.AddSingleton<IDrugInteractionChecker, StaticDrugInteractionChecker>();
        services.AddSingleton<IPrescriptionIssuedNotifier, LoggingPrescriptionIssuedNotifier>();
        services.AddSingleton<IPrescriptionCancelledNotifier, LoggingPrescriptionCancelledNotifier>();
        services.AddSingleton<IDrugInteractionAlertNotifier, LoggingDrugInteractionAlertNotifier>();
        services.AddSingleton<IAppointmentConfirmationNotifier, LoggingAppointmentConfirmationNotifier>();
        services.AddSingleton<IAppointmentRatingPromptNotifier, LoggingAppointmentRatingPromptNotifier>();
        services.AddSingleton<IAppointmentRescheduleNotifier, LoggingAppointmentRescheduleNotifier>();
        services.AddSingleton<IAppointmentReminderNotifier, LoggingAppointmentReminderNotifier>();
        services.AddScoped<IAppointmentReminderDispatcher, AppointmentReminderDispatcher>();
        services.AddScoped<ILicenseVerificationQueueRepository, LicenseVerificationQueueRepository>();
        services.AddScoped<IDoctorRegistrationWorkflow, DoctorRegistrationWorkflow>();
        services.AddScoped<ILicenseVerificationWorkflow, LicenseVerificationWorkflow>();
        services.AddScoped<IDoctorProfileUpdateWorkflow, DoctorProfileUpdateWorkflow>();
        services.AddScoped<ISearchService, PostgresDoctorSearchService>();
        services.AddSingleton<IAuditLogCentralStore, LoggingAuditLogCentralStore>();
        services.AddScoped<IAnalyticsClient, FallbackAnalyticsClient>();
        services.AddScoped<ISocialIdentityVerifier, SocialIdentityVerifier>();
        services.AddScoped<ICurrentUserAccessor, HttpCurrentUserAccessor>();
        services.AddScoped<IHealthRecordProfileChangeRepository, HealthRecordProfileChangeRepository>();
        services.AddSingleton<IStorageService, LocalFileStorageService>();
        services.AddHttpContextAccessor();

        services
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>(ConfigureIdentity)
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };
            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });

        services.AddHostedService<IdentityDataSeedingHostedService>();

        services.AddTransient<OutboxProcessorJob>();
        services.AddTransient<ScheduledRemindersJob>();
        services.AddTransient<CriticalNotificationSmsFallbackJob>();
        return services;
    }

    private static void ConfigureIdentity(IdentityOptions options)
    {
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.User.RequireUniqueEmail = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.SignIn.RequireConfirmedEmail = false;
        options.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
        options.Tokens.ChangePhoneNumberTokenProvider = TokenOptions.DefaultPhoneProvider;
    }
}
