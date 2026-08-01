using HealthPlatform.Domain.Common;
using HealthPlatform.Domain.Admin.Events;

namespace HealthPlatform.Domain.Admin;

public sealed class PlatformConfiguration : Entity
{
    public static readonly Guid SingletonId = Guid.Parse("01900000-0000-7000-8000-000000000001");

    public const int DefaultCreditBalanceWarningThresholdPercent = 80;
    public const int DefaultCreditRepaymentDueDays = 30;
    public const long DefaultInstalmentMinimumExpenseMinorUnits = 10_000;
    public const long DefaultInstalmentLateFeeMinorUnits = 500;
    public const int DefaultInstalmentMaxInstalments = 12;
    public const int DefaultInstalmentReminderLeadHours = 24;
    public const int DefaultInstalmentMissedPaymentGraceHours = 24;
    public const int DefaultEarlyCancellationWindowHours = 2;
    public const decimal DefaultLateCancellationRetentionPercentValue = 100m;
    public const int MaxProhibitedTerms = 200;
    public const int MaxProhibitedTermLength = 100;

    public static readonly IReadOnlyList<string> DefaultProhibitedContentTerms =
    [
        "scammer",
        "fraudster",
        "kill him",
        "kill her",
        "hate speech",
        "racial slur",
        "go die",
        "worthless quack",
        "fake license",
        "bribe me"
    ];

    private readonly List<string> _prohibitedContentTerms = [];

    private PlatformConfiguration()
    {
    }

    public int CreditBalanceWarningThresholdPercent { get; private set; }

    public int CreditDefaultRepaymentDueDays { get; private set; }

    public long InstalmentMinimumExpenseMinorUnits { get; private set; }

    public long InstalmentLateFeeMinorUnits { get; private set; }

    public int InstalmentMaxInstalments { get; private set; }

    public int InstalmentReminderLeadHours { get; private set; }

    public int InstalmentMissedPaymentGraceHours { get; private set; }

    public int EarlyCancellationWindowHours { get; private set; }

    public decimal DefaultLateCancellationRetentionPercent { get; private set; }

    public IReadOnlyList<string> ProhibitedContentTerms => _prohibitedContentTerms;

    public Guid? UpdatedByAdminUserId { get; private set; }

    public static PlatformConfiguration CreateDefault()
    {
        var configuration = new PlatformConfiguration
        {
            Id = SingletonId,
            CreditBalanceWarningThresholdPercent = DefaultCreditBalanceWarningThresholdPercent,
            CreditDefaultRepaymentDueDays = DefaultCreditRepaymentDueDays,
            InstalmentMinimumExpenseMinorUnits = DefaultInstalmentMinimumExpenseMinorUnits,
            InstalmentLateFeeMinorUnits = DefaultInstalmentLateFeeMinorUnits,
            InstalmentMaxInstalments = DefaultInstalmentMaxInstalments,
            InstalmentReminderLeadHours = DefaultInstalmentReminderLeadHours,
            InstalmentMissedPaymentGraceHours = DefaultInstalmentMissedPaymentGraceHours,
            EarlyCancellationWindowHours = DefaultEarlyCancellationWindowHours,
            DefaultLateCancellationRetentionPercent = DefaultLateCancellationRetentionPercentValue
        };

        configuration._prohibitedContentTerms.AddRange(DefaultProhibitedContentTerms);
        return configuration;
    }

    public void Update(
        int creditBalanceWarningThresholdPercent,
        int creditDefaultRepaymentDueDays,
        long instalmentMinimumExpenseMinorUnits,
        long instalmentLateFeeMinorUnits,
        int instalmentMaxInstalments,
        int instalmentReminderLeadHours,
        int instalmentMissedPaymentGraceHours,
        int earlyCancellationWindowHours,
        decimal defaultLateCancellationRetentionPercent,
        IReadOnlyList<string> prohibitedContentTerms,
        Guid updatedByAdminUserId,
        DateTime updatedAtUtc)
    {
        Validate(
            creditBalanceWarningThresholdPercent,
            creditDefaultRepaymentDueDays,
            instalmentMinimumExpenseMinorUnits,
            instalmentLateFeeMinorUnits,
            instalmentMaxInstalments,
            instalmentReminderLeadHours,
            instalmentMissedPaymentGraceHours,
            earlyCancellationWindowHours,
            defaultLateCancellationRetentionPercent,
            prohibitedContentTerms,
            updatedByAdminUserId,
            updatedAtUtc);

        CreditBalanceWarningThresholdPercent = creditBalanceWarningThresholdPercent;
        CreditDefaultRepaymentDueDays = creditDefaultRepaymentDueDays;
        InstalmentMinimumExpenseMinorUnits = instalmentMinimumExpenseMinorUnits;
        InstalmentLateFeeMinorUnits = instalmentLateFeeMinorUnits;
        InstalmentMaxInstalments = instalmentMaxInstalments;
        InstalmentReminderLeadHours = instalmentReminderLeadHours;
        InstalmentMissedPaymentGraceHours = instalmentMissedPaymentGraceHours;
        EarlyCancellationWindowHours = earlyCancellationWindowHours;
        DefaultLateCancellationRetentionPercent = defaultLateCancellationRetentionPercent;
        UpdatedByAdminUserId = updatedByAdminUserId;
        UpdatedAtUtc = updatedAtUtc;

        _prohibitedContentTerms.Clear();
        _prohibitedContentTerms.AddRange(
            prohibitedContentTerms
                .Select(term => term.Trim().ToLowerInvariant())
                .Where(term => term.Length > 0)
                .Distinct(StringComparer.Ordinal));

        RaiseDomainEvent(new PlatformConfigurationUpdatedDomainEvent(
            Id,
            updatedByAdminUserId,
            updatedAtUtc));
    }

    private static void Validate(
        int creditBalanceWarningThresholdPercent,
        int creditDefaultRepaymentDueDays,
        long instalmentMinimumExpenseMinorUnits,
        long instalmentLateFeeMinorUnits,
        int instalmentMaxInstalments,
        int instalmentReminderLeadHours,
        int instalmentMissedPaymentGraceHours,
        int earlyCancellationWindowHours,
        decimal defaultLateCancellationRetentionPercent,
        IReadOnlyList<string> prohibitedContentTerms,
        Guid updatedByAdminUserId,
        DateTime updatedAtUtc)
    {
        if (creditBalanceWarningThresholdPercent is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(creditBalanceWarningThresholdPercent),
                "Credit balance warning threshold percent must be between 1 and 100.");
        }

        if (creditDefaultRepaymentDueDays is < 1 or > 365)
        {
            throw new ArgumentOutOfRangeException(
                nameof(creditDefaultRepaymentDueDays),
                "Credit repayment due days must be between 1 and 365.");
        }

        if (instalmentMinimumExpenseMinorUnits <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(instalmentMinimumExpenseMinorUnits),
                "Instalment minimum expense must be positive.");
        }

        if (instalmentLateFeeMinorUnits < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(instalmentLateFeeMinorUnits),
                "Instalment late fee cannot be negative.");
        }

        if (instalmentMaxInstalments is < 1 or > 60)
        {
            throw new ArgumentOutOfRangeException(
                nameof(instalmentMaxInstalments),
                "Max instalments must be between 1 and 60.");
        }

        if (instalmentReminderLeadHours is < 1 or > 168)
        {
            throw new ArgumentOutOfRangeException(
                nameof(instalmentReminderLeadHours),
                "Instalment reminder lead hours must be between 1 and 168.");
        }

        if (instalmentMissedPaymentGraceHours is < 0 or > 168)
        {
            throw new ArgumentOutOfRangeException(
                nameof(instalmentMissedPaymentGraceHours),
                "Instalment missed-payment grace hours must be between 0 and 168.");
        }

        if (earlyCancellationWindowHours is < 0 or > 168)
        {
            throw new ArgumentOutOfRangeException(
                nameof(earlyCancellationWindowHours),
                "Early cancellation window hours must be between 0 and 168.");
        }

        if (defaultLateCancellationRetentionPercent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(defaultLateCancellationRetentionPercent),
                "Default late cancellation retention percent must be between 0 and 100.");
        }

        ArgumentNullException.ThrowIfNull(prohibitedContentTerms);

        if (prohibitedContentTerms.Count > MaxProhibitedTerms)
        {
            throw new ArgumentException(
                $"Prohibited content terms cannot exceed {MaxProhibitedTerms} entries.",
                nameof(prohibitedContentTerms));
        }

        if (prohibitedContentTerms.Any(term => string.IsNullOrWhiteSpace(term)
            || term.Trim().Length > MaxProhibitedTermLength))
        {
            throw new ArgumentException(
                $"Each prohibited term must be non-empty and at most {MaxProhibitedTermLength} characters.",
                nameof(prohibitedContentTerms));
        }

        if (updatedByAdminUserId == Guid.Empty)
        {
            throw new ArgumentException("Admin user id is required.", nameof(updatedByAdminUserId));
        }

        if (updatedAtUtc == default || updatedAtUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Updated timestamp must be UTC.", nameof(updatedAtUtc));
        }
    }
}
