using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using HealthPlatform.Application;
using HealthPlatform.Application.Admin.Accounts;
using HealthPlatform.Application.Admin.Analytics;
using HealthPlatform.Application.Admin.Configuration;
using HealthPlatform.Application.Admin.Dashboard;
using HealthPlatform.Application.Admin.LicenseVerifications;
using HealthPlatform.Application.Analytics;
using HealthPlatform.Application.Appointments;
using HealthPlatform.Application.Audit;
using HealthPlatform.Application.Auth;
using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Application.HealthRecords;
using HealthPlatform.Application.Identity;
using HealthPlatform.Application.Identity.Erasure;
using HealthPlatform.Application.Identity.RegisterPatient;
using HealthPlatform.Application.Identity.UpdateDoctorProfile;
using HealthPlatform.Application.Identity.UpdatePatientProfile;
using HealthPlatform.Application.Notifications;
using HealthPlatform.Application.Notifications.Realtime;
using HealthPlatform.Application.Outbox;
using HealthPlatform.Application.Payments;
using HealthPlatform.Application.Prescriptions;
using HealthPlatform.Application.Prescriptions.DrugInteractions;
using HealthPlatform.Application.Ratings;
using HealthPlatform.Application.Search;
using HealthPlatform.Application.Security;
using HealthPlatform.Application.Storage;
using HealthPlatform.Application.Telemedicine;
using HealthPlatform.Application.Telemedicine.Realtime;
using HealthPlatform.Domain.Identity;
using HealthPlatform.Infrastructure.Admin;
using HealthPlatform.Infrastructure.Analytics;
using HealthPlatform.Infrastructure.Appointments;
using HealthPlatform.Infrastructure.Auth;
using HealthPlatform.Infrastructure.DoctorDashboard;
using HealthPlatform.Infrastructure.HealthRecords;
using HealthPlatform.Infrastructure.Identity;
using HealthPlatform.Infrastructure.MongoDb;
using HealthPlatform.Infrastructure.Notifications;
using HealthPlatform.Infrastructure.Notifications.Routing;
using HealthPlatform.Infrastructure.Outbox;
using HealthPlatform.Infrastructure.Payments;
using HealthPlatform.Infrastructure.Persistence;
using HealthPlatform.Infrastructure.Persistence.Interceptors;
using HealthPlatform.Infrastructure.Persistence.Repositories;
using HealthPlatform.Infrastructure.Prescriptions;
using HealthPlatform.Infrastructure.Storage;
using HealthPlatform.Infrastructure.Telemedicine;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Tests.Support;

/// <summary>
/// In-memory Identity + patient registration stack for unit and integration tests.
/// </summary>
public sealed class PatientRegistrationTestHost : IAsyncDisposable
{
    public const string ValidPassword = "ValidPassw0rd!12";

    private readonly ServiceProvider _serviceProvider;
    private readonly TestCurrentUserAccessor _currentUser = new();
    private readonly string _databaseName = Guid.NewGuid().ToString("N");
    private readonly CapturingSearchService _searchService = new();
    private readonly CapturingTelemedicineRealtimeNotifier _telemedicineRealtimeNotifier = new();
    private readonly CapturingPaymentFailedNotifier _paymentFailedNotifier = new();
    private readonly CapturingAppointmentRatingPromptNotifier _appointmentRatingPromptNotifier = new();
    private readonly CapturingDoctorRatingRecalculationScheduler _doctorRatingRecalculationScheduler = new();

    public PatientRegistrationTestHost(
        IAppointmentConfirmationNotifier? appointmentConfirmationNotifier = null,
        IAppointmentRescheduleNotifier? appointmentRescheduleNotifier = null,
        IPrescriptionIssuedNotifier? prescriptionIssuedNotifier = null,
        IPrescriptionCancelledNotifier? prescriptionCancelledNotifier = null,
        IDrugInteractionAlertNotifier? drugInteractionAlertNotifier = null,
        FakeTimeProvider? timeProvider = null)
    {
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Warning));
        services.AddHttpContextAccessor();
        services.AddAuthentication();
        services.AddApplication();

        RegisterPersistence(services);
        RegisterIdentity(services);
        RegisterClinicalServices(services);
        RegisterNotifiers(
            services,
            appointmentConfirmationNotifier,
            appointmentRescheduleNotifier,
            prescriptionIssuedNotifier,
            prescriptionCancelledNotifier,
            drugInteractionAlertNotifier);
        RegisterPlatformServices(services);
        RegisterTime(services, timeProvider);
        RegisterPaymentGateways(services);
        RegisterPaymentCompletionServices(services, _paymentFailedNotifier);
        RegisterNotifications(services, appointmentConfirmationNotifier);

        _serviceProvider = services.BuildServiceProvider();
        SeedRolesAsync().GetAwaiter().GetResult();
    }

    public TestCurrentUserAccessor CurrentUser => _currentUser;

    public CapturingSearchService SearchService => _searchService;

    public CapturingTelemedicineRealtimeNotifier TelemedicineRealtimeNotifier => _telemedicineRealtimeNotifier;

    public CapturingPaymentFailedNotifier PaymentFailedNotifier => _paymentFailedNotifier;

    public CapturingAppointmentRatingPromptNotifier AppointmentRatingPromptNotifier =>
        _appointmentRatingPromptNotifier;

    public CapturingDoctorRatingRecalculationScheduler DoctorRatingRecalculationScheduler =>
        _doctorRatingRecalculationScheduler;

    public ISender Sender => _serviceProvider.GetRequiredService<ISender>();

    public InMemoryHealthRecordEntryRepository HealthRecordEntryRepository =>
        _serviceProvider.GetRequiredService<InMemoryHealthRecordEntryRepository>();

    public ApplicationDbContext DbContext => _serviceProvider.GetRequiredService<ApplicationDbContext>();

    public T GetRequiredService<T>() where T : notnull =>
        _serviceProvider.GetRequiredService<T>();

    public static string CreateSocialIdToken(string subject, string? email = null, string? name = null)
    {
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, subject) };
        if (!string.IsNullOrWhiteSpace(email))
        {
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, email));
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            claims.Add(new Claim(JwtRegisteredClaimNames.Name, name));
        }

        var token = new JwtSecurityToken(claims: claims);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async ValueTask DisposeAsync() => await _serviceProvider.DisposeAsync();

    private void RegisterPersistence(IServiceCollection services)
    {
        services.AddSingleton<AuditLogImmutabilityInterceptor>();
        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseInMemoryDatabase(_databaseName);
            options.AddInterceptors(sp.GetRequiredService<AuditLogImmutabilityInterceptor>());
        });
    }

    private static void RegisterIdentity(IServiceCollection services)
    {
        services
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddSingleton<IHostEnvironment>(new TestHostEnvironment());
        services.Configure<SocialIdentityVerifierOptions>(options =>
        {
            options.AllowUnverifiedTokensInDevelopment = true;
        });
        services.Configure<StorageOptions>(options =>
        {
            options.LocalRootPath = Path.Combine(Path.GetTempPath(), "healthplatform-tests", Guid.NewGuid().ToString("N"));
        });
        services.AddScoped<ISocialIdentityVerifier, SocialIdentityVerifier>();
        services.AddScoped<IPatientRegistrationWorkflow, PatientRegistrationWorkflow>();
        services.AddScoped<IPatientProfileUpdateWorkflow, PatientProfileUpdateWorkflow>();
        services.AddScoped<IDoctorRegistrationWorkflow, DoctorRegistrationWorkflow>();
        services.AddScoped<ILicenseVerificationWorkflow, LicenseVerificationWorkflow>();
        services.AddScoped<IDoctorProfileUpdateWorkflow, DoctorProfileUpdateWorkflow>();
        services.AddScoped<IUserLoginAccessService, UserLoginAccessService>();
        services.AddSingleton<IDoctorLicenseVerificationNotifier, LoggingDoctorLicenseVerificationNotifier>();
    }

    private void RegisterClinicalServices(IServiceCollection services)
    {
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IPatientErasureRetentionEvaluator, PatientErasureRetentionEvaluator>();
        services.AddScoped<IPatientIdentityAnonymizer, PatientIdentityAnonymizer>();
        services.Configure<PatientErasureOptions>(_ => { });
        services.AddScoped<IHealthRecordRepository, HealthRecordRepository>();
        services.AddScoped<IHealthRecordAccessRepository, HealthRecordAccessRepository>();
        services.AddScoped<IHealthRecordAccessGuard, HealthRecordAccessGuard>();
        services.AddScoped<IHealthRecordAccessAuditService, HealthRecordAccessAuditService>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddSingleton<CapturingAuditLogShippingScheduler>();
        services.AddSingleton<IAuditLogShippingScheduler>(sp =>
            sp.GetRequiredService<CapturingAuditLogShippingScheduler>());
        services.AddSingleton<CapturingAuditLogCentralStore>();
        services.AddSingleton<IAuditLogCentralStore>(sp =>
            sp.GetRequiredService<CapturingAuditLogCentralStore>());
        services.AddSingleton<IAuditContextAccessor>(new TestAuditContextAccessor());
        services.AddScoped<IHealthRecordProfileChangeRepository, HealthRecordProfileChangeRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentCompletionService, AppointmentCompletionService>();
        services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();
        services.AddSingleton<IDrugInteractionChecker, StaticDrugInteractionChecker>();
        services.Configure<RtcOptions>(_ => { });
        services.AddSingleton<IRtcProviderResolver, ConfigurableRtcProviderResolver>();
        services.AddSingleton<IRtcTokenService, RtcTokenService>();
        services.AddScoped<ITelemedicineSessionRepository, TelemedicineSessionRepository>();
        services.AddScoped<ITelemedicineSessionParticipantService, TelemedicineSessionParticipantService>();
        services.AddSingleton<ITelemedicineRealtimeNotifier>(_telemedicineRealtimeNotifier);
        services.AddSingleton<InMemoryTelemedicineSessionSummaryRepository>();
        services.AddSingleton<InMemoryHealthRecordEntryRepository>();
        services.AddSingleton<ITelemedicineSessionSummaryRepository>(sp =>
            sp.GetRequiredService<InMemoryTelemedicineSessionSummaryRepository>());
        services.AddSingleton<IHealthRecordEntryRepository>(sp =>
            sp.GetRequiredService<InMemoryHealthRecordEntryRepository>());
        services.AddScoped<ILicenseVerificationQueueRepository, LicenseVerificationQueueRepository>();
        services.AddSingleton<IHealthRecordPdfGenerator, QuestPdfHealthRecordPdfGenerator>();
    }

    private void RegisterNotifiers(
        IServiceCollection services,
        IAppointmentConfirmationNotifier? appointmentConfirmationNotifier,
        IAppointmentRescheduleNotifier? appointmentRescheduleNotifier,
        IPrescriptionIssuedNotifier? prescriptionIssuedNotifier,
        IPrescriptionCancelledNotifier? prescriptionCancelledNotifier,
        IDrugInteractionAlertNotifier? drugInteractionAlertNotifier)
    {
        if (prescriptionIssuedNotifier is not null)
        {
            services.AddSingleton(prescriptionIssuedNotifier);
        }
        else
        {
            services.AddSingleton<IPrescriptionIssuedNotifier, LoggingPrescriptionIssuedNotifier>();
        }

        if (prescriptionCancelledNotifier is not null)
        {
            services.AddSingleton(prescriptionCancelledNotifier);
        }
        else
        {
            services.AddSingleton<IPrescriptionCancelledNotifier, LoggingPrescriptionCancelledNotifier>();
        }

        if (drugInteractionAlertNotifier is not null)
        {
            services.AddSingleton(drugInteractionAlertNotifier);
        }
        else
        {
            services.AddSingleton<IDrugInteractionAlertNotifier, LoggingDrugInteractionAlertNotifier>();
        }

        if (appointmentConfirmationNotifier is not null)
        {
            services.AddSingleton(appointmentConfirmationNotifier);
        }

        if (appointmentRescheduleNotifier is not null)
        {
            services.AddSingleton(appointmentRescheduleNotifier);
        }
        else
        {
            services.AddSingleton<IAppointmentRescheduleNotifier, LoggingAppointmentRescheduleNotifier>();
        }

        services.AddSingleton<IAppointmentRatingPromptNotifier>(_appointmentRatingPromptNotifier);
        services.AddSingleton<IDoctorRatingRecalculationScheduler>(_doctorRatingRecalculationScheduler);
        services.AddSingleton<IAppointmentReminderNotifier, LoggingAppointmentReminderNotifier>();
    }

    private void RegisterPlatformServices(IServiceCollection services)
    {
        services.AddScoped<IDoctorDashboardRepository, DoctorDashboardRepository>();
        services.AddScoped<IDoctorRevenueAnalyticsRepository, DoctorRevenueAnalyticsRepository>();
        services.AddScoped<IDoctorPatientAnalyticsRepository, DoctorPatientAnalyticsRepository>();
        services.AddSingleton<IDoctorDashboardCache, RedisDoctorDashboardCache>();
        services.AddScoped<IAdminDashboardRepository, AdminDashboardRepository>();
        services.AddScoped<IAdminAnalyticsReportRepository, AdminAnalyticsReportRepository>();
        services.AddScoped<IAnalyticsClient, FallbackAnalyticsClient>();
        services.AddScoped<IAdminAccountReadRepository, AdminAccountReadRepository>();
        services.AddScoped<IAdminLicenseVerificationQueueReadRepository, AdminLicenseVerificationQueueReadRepository>();
        services.AddScoped<IPlatformConfigurationRepository, PlatformConfigurationRepository>();
        services.AddScoped<IPlatformConfigurationProvider, PlatformConfigurationProvider>();
        services.AddScoped<IDoctorReviewRepository, DoctorReviewRepository>();
        services.AddScoped<IDoctorRatingRecalculationService, DoctorRatingRecalculationService>();
        services.AddSingleton<ISearchService>(_searchService);
        services.AddSingleton<ICurrentUserAccessor>(_currentUser);
        services.AddSingleton<IStorageService, LocalFileStorageService>();
        services.AddDistributedMemoryCache();
    }

    private static void RegisterTime(IServiceCollection services, FakeTimeProvider? timeProvider)
    {
        if (timeProvider is not null)
        {
            services.AddSingleton<TimeProvider>(timeProvider);
            services.AddSingleton(timeProvider);
            services.AddSingleton<ISlotHoldService, InMemorySlotHoldService>();
            return;
        }

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<ISlotHoldService, InMemorySlotHoldService>();
    }

    private static void RegisterNotifications(
        IServiceCollection services,
        IAppointmentConfirmationNotifier? appointmentConfirmationNotifier)
    {
        services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceRepository>();
        services.AddSingleton<INotificationPreferenceCache, RedisNotificationPreferenceCache>();
        services.AddScoped<INotificationPreferenceService, NotificationPreferenceService>();
        services.AddScoped<INotificationPreferenceResolver, StoredNotificationPreferenceResolver>();
        services.AddScoped<IUserRoleResolver, IdentityUserRoleResolver>();
        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();
        services.AddScoped<INotificationLogWriter, NotificationLogWriter>();
        services.AddScoped<ICriticalNotificationSmsFallbackRepository, CriticalNotificationSmsFallbackRepository>();
        services.AddSingleton<ICriticalNotificationSmsFallbackScheduler, CapturingCriticalNotificationSmsFallbackScheduler>();
        services.AddSingleton<INotificationRealtimeNotifier, NoOpNotificationRealtimeNotifier>();
        services.AddScoped<INotificationDispatcher, NotificationDispatcher>();
        services.AddScoped<INotificationChannelGatewayResolver, NotificationChannelGatewayResolver>();
        services.AddSingleton<IPushNotificationGateway, Infrastructure.Notifications.Gateways.LoggingPushNotificationGateway>();
        services.AddSingleton<ISmsNotificationGateway, Infrastructure.Notifications.Gateways.LoggingSmsNotificationGateway>();
        services.AddSingleton<IEmailNotificationGateway, Infrastructure.Notifications.Gateways.LoggingEmailNotificationGateway>();
        services.AddScoped<INotificationRecipientResolver, IdentityNotificationRecipientResolver>();
        if (appointmentConfirmationNotifier is null)
        {
            services.AddScoped<IAppointmentConfirmationNotifier, RoutingAppointmentConfirmationNotifier>();
        }
    }

    private static void RegisterPaymentCompletionServices(
        IServiceCollection services,
        CapturingPaymentFailedNotifier paymentFailedNotifier)
    {
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddSingleton<IPaymentReceiptGenerator, TextPaymentReceiptGenerator>();
        services.AddScoped<IPaymentCompletionService, PaymentCompletionService>();
        services.AddScoped<IPaymentFailureService, PaymentFailureService>();
        services.AddScoped<IPaymentFailureCompensationService, PaymentFailureCompensationService>();
        services.AddSingleton<CapturingPaymentFailureCompensationScheduler>();
        services.AddSingleton<IPaymentFailureCompensationScheduler>(sp =>
            sp.GetRequiredService<CapturingPaymentFailureCompensationScheduler>());
        services.AddSingleton<IPaymentFailedNotifier>(paymentFailedNotifier);
    }

    private static void RegisterPaymentGateways(IServiceCollection services)
    {
        services.AddSingleton<IHttpClientFactory>(_ => new TestHttpClientFactory());
        services.Configure<PaymentGatewaysOptions>(_ => { });
        services.AddSingleton<IPaymentGateway, FlutterwavePaymentGateway>();
        services.AddSingleton<IPaymentGatewayResolver, PaymentGatewayResolver>();
        services.AddSingleton<IPaymentWebhookIdempotencyStore, InMemoryPaymentWebhookIdempotencyStore>();
    }

    private async Task SeedRolesAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in ApplicationRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }
    }

    private sealed class TestHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;

        public string ApplicationName { get; set; } = "HealthPlatform.Tests";

        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
