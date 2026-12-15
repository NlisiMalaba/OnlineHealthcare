using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MvpScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "adherence_events");

            migrationBuilder.DropTable(
                name: "antenatal_checkup_schedule_entries");

            migrationBuilder.DropTable(
                name: "antenatal_records");

            migrationBuilder.DropTable(
                name: "birth_plans");

            migrationBuilder.DropTable(
                name: "care_plans");

            migrationBuilder.DropTable(
                name: "child_profiles");

            migrationBuilder.DropTable(
                name: "consecutive_low_mood_prompts");

            migrationBuilder.DropTable(
                name: "consecutive_missed_dose_alerts");

            migrationBuilder.DropTable(
                name: "credit_line_transactions");

            migrationBuilder.DropTable(
                name: "disputes");

            migrationBuilder.DropTable(
                name: "emergency_alert_contact_deliveries");

            migrationBuilder.DropTable(
                name: "emergency_alerts");

            migrationBuilder.DropTable(
                name: "growth_entries");

            migrationBuilder.DropTable(
                name: "health_goals");

            migrationBuilder.DropTable(
                name: "instalment_payments");

            migrationBuilder.DropTable(
                name: "instalment_plans");

            migrationBuilder.DropTable(
                name: "insurance_claims");

            migrationBuilder.DropTable(
                name: "inventory_items");

            migrationBuilder.DropTable(
                name: "lab_orders");

            migrationBuilder.DropTable(
                name: "lab_partners");

            migrationBuilder.DropTable(
                name: "lab_results");

            migrationBuilder.DropTable(
                name: "maternal_care_access_grants");

            migrationBuilder.DropTable(
                name: "medication_dose_reminders");

            migrationBuilder.DropTable(
                name: "medication_orders");

            migrationBuilder.DropTable(
                name: "medication_schedules");

            migrationBuilder.DropTable(
                name: "mood_chart_sharing_consents");

            migrationBuilder.DropTable(
                name: "next_of_kin_contacts");

            migrationBuilder.DropTable(
                name: "next_of_kin_notification_deliveries");

            migrationBuilder.DropTable(
                name: "patient_credit_lines");

            migrationBuilder.DropTable(
                name: "patient_insurance_policies");

            migrationBuilder.DropTable(
                name: "pharmacies");

            migrationBuilder.DropTable(
                name: "queue_entries");

            migrationBuilder.DropTable(
                name: "radiology_reports");

            migrationBuilder.DropTable(
                name: "referral_health_record_access_grants");

            migrationBuilder.DropTable(
                name: "referrals");

            migrationBuilder.DropTable(
                name: "second_opinions");

            migrationBuilder.DropTable(
                name: "therapy_sessions");

            migrationBuilder.DropTable(
                name: "vaccination_records");

            migrationBuilder.DropTable(
                name: "vaccination_schedule_entries");

            migrationBuilder.DropTable(
                name: "wellness_entries");

            migrationBuilder.CreateIndex(
                name: "IX_doctors_AverageRating",
                table: "doctors",
                column: "AverageRating");

            migrationBuilder.CreateIndex(
                name: "IX_doctors_VerificationStatus_Specialty",
                table: "doctors",
                columns: new[] { "VerificationStatus", "Specialty" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_doctors_AverageRating",
                table: "doctors");

            migrationBuilder.DropIndex(
                name: "IX_doctors_VerificationStatus_Specialty",
                table: "doctors");

            migrationBuilder.CreateTable(
                name: "adherence_events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ScheduleId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduledAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adherence_events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "antenatal_checkup_schedule_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AntenatalRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    CheckupEntryRef = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    GestationalAgeWeeks = table.Column<int>(type: "integer", nullable: false),
                    RecommendedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_antenatal_checkup_schedule_entries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "antenatal_records",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EntryRefs = table.Column<string>(type: "jsonb", nullable: false),
                    EstimatedDueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    FetalMonitoringReminderIntervalDays = table.Column<int>(type: "integer", nullable: true),
                    GestationalAgeWeeks = table.Column<int>(type: "integer", nullable: false),
                    LastFetalMonitoringReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextFetalMonitoringReminderAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextReminderAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ObstetricDoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_antenatal_records", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "birth_plans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AntenatalRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_birth_plans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "care_plans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Condition = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    MonitoringTargets = table.Column<string>(type: "jsonb", nullable: false),
                    NextReviewAt = table.Column<DateOnly>(type: "date", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewIntervalDays = table.Column<int>(type: "integer", nullable: false),
                    ReviewReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Tasks = table.Column<string>(type: "jsonb", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_care_plans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "child_profiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BloodType = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    GuardianId = table.Column<Guid>(type: "uuid", nullable: false),
                    HealthRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    KnownAllergies = table.Column<string[]>(type: "text[]", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_child_profiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "consecutive_low_mood_prompts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    StreakEndLoggedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TriggeredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TriggeringMoodLogId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_consecutive_low_mood_prompts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "consecutive_missed_dose_alerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    StreakEndScheduledAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TriggeredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TriggeringAdherenceEventId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_consecutive_missed_dose_alerts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "credit_line_transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AmountMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreditLineId = table.Column<Guid>(type: "uuid", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    LabOrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    MedicationOrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    OutstandingBalanceAfterMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RepaymentDueAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RepaymentReminderSent = table.Column<bool>(type: "boolean", nullable: false),
                    TransactionType = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_credit_line_transactions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "disputes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClosedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClosedByAdminUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    ReporterPartyType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ReporterUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResolutionNotes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    RespondentPartyType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    RespondentUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Subject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_disputes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emergency_alert_contact_deliveries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EmergencyAlertId = table.Column<Guid>(type: "uuid", nullable: false),
                    NextOfKinContactId = table.Column<Guid>(type: "uuid", nullable: false),
                    PushStatus = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    SmsStatus = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emergency_alert_contact_deliveries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emergency_alerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: true),
                    Longitude = table.Column<double>(type: "double precision", nullable: true),
                    Outcome = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OverallStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResolvedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolvedByActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    RespondingParty = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TriggerReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    TriggerSource = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    TriggeredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TriggeredByDoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emergency_alerts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "growth_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChildProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    HeightCm = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    MilestoneNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    WeightKg = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_growth_entries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "health_goals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CustomLabel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MetricType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    TargetValue = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Unit = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_health_goals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "instalment_payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AmountMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DueReminderSent = table.Column<bool>(type: "boolean", nullable: false),
                    InstalmentPlanId = table.Column<Guid>(type: "uuid", nullable: false),
                    LateFeeMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    MissedRecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PaidAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    SequenceNumber = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instalment_payments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "instalment_plans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    FirstDueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Frequency = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    InstalmentAmountMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    LabOrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    MedicationOrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    PaidInstalments = table.Column<int>(type: "integer", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    TotalAmountMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    TotalInstalments = table.Column<int>(type: "integer", nullable: false),
                    TotalRepayableMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instalment_plans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "insurance_claims",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AmountMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    ClaimType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    InsurerClaimReference = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    InsurerCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    LabOrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastStatusCheckedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    MedicationOrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientInsurancePolicyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    StatusReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SubmittedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insurance_claims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "inventory_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LowStockThreshold = table.Column<int>(type: "integer", nullable: false),
                    MedicationName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MedicationSku = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    PharmacyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventory_items", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "lab_orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApprovedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClinicalNotes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    HealthRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    LabPartnerCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    LabPartnerOrderReference = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    OrderingDoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestSource = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    TestCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lab_orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "lab_partners",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ContactEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    ContactPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    VerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lab_partners", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "lab_results",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContentType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FileName = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    HealthRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCritical = table.Column<bool>(type: "boolean", nullable: false),
                    LabOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    LabPartnerCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    LabPartnerOrderReference = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    OrderingDoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    TestCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lab_results", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "maternal_care_access_grants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AntenatalRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    GrantedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ShareAntenatalRecord = table.Column<bool>(type: "boolean", nullable: false),
                    ShareBirthPlan = table.Column<bool>(type: "boolean", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_maternal_care_access_grants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "medication_dose_reminders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduleId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduledAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medication_dose_reminders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "medication_orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClarificationMessage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeliveryAddress = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DeliveryAgentName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    DeliveryType = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Dosage = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DurationDays = table.Column<int>(type: "integer", nullable: false),
                    Frequency = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MedicationName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MedicationSku = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymentRetryExpiresAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PharmacyId = table.Column<Guid>(type: "uuid", nullable: false),
                    PrescriptionId = table.Column<Guid>(type: "uuid", nullable: false),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SpecialInstructions = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    TrackingUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medication_orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "medication_schedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DoseTimes = table.Column<DateTime[]>(type: "timestamp with time zone[]", nullable: false),
                    MedicationName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    PrescriptionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medication_schedules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "mood_chart_sharing_consents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GrantedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TherapistId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mood_chart_sharing_consents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "next_of_kin_contacts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: true),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsMentalHealthContact = table.Column<bool>(type: "boolean", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Relationship = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_next_of_kin_contacts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "next_of_kin_notification_deliveries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Channel = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FinalizedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastAttemptAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextOfKinContactId = table.Column<Guid>(type: "uuid", nullable: false),
                    NextRetryAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NotificationType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferenceId = table.Column<Guid>(type: "uuid", nullable: false),
                    RetryCount = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_next_of_kin_notification_deliveries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "patient_credit_lines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreditLimitMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    CreditScore = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    OutstandingBalanceMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_credit_lines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "patient_insurance_policies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    InsurerCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    MemberNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    PolicyNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_insurance_policies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pharmacies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ContactEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    ContactPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    LogoStorageKey = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    VerificationStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pharmacies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "queue_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ActualWaitMinutes = table.Column<int>(type: "integer", nullable: true),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentScheduledAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ArrivalStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    EstimatedWaitMinutes = table.Column<int>(type: "integer", nullable: false),
                    JoinedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PositionTwoNotifiedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    QueuePosition = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_queue_entries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "radiology_reports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    HealthRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    ImagingStorageKeysJson = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    LabOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    LabPartnerCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    LabPartnerOrderReference = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    OrderingDoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReportContentType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ReportFileName = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                    ReportStorageKey = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_radiology_reports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "referral_health_record_access_grants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    GrantedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferralId = table.Column<Guid>(type: "uuid", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SharedHealthRecordSections = table.Column<string>(type: "jsonb", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_referral_health_record_access_grants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "referrals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClinicalNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ConsultationSummaryEntryId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientConsentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ReceivingDoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReceivingHospitalName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ReferringDoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    RespondedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResponseReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    SharedHealthRecordSections = table.Column<string>(type: "jsonb", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    TimeoutReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_referrals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "second_opinions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccessGrantedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AccessRevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClinicalNotes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    ConsultingDoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeclineReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RespondedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResponseEntryId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SharedSections = table.Column<string>(type: "jsonb", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_second_opinions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "therapy_sessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AppointmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    BroaderAccessGranted = table.Column<bool>(type: "boolean", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsVisibleToPatient = table.Column<bool>(type: "boolean", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SummaryEntryId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    SummaryRef = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    TherapistId = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_therapy_sessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "vaccination_records",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AdministeredDate = table.Column<DateOnly>(type: "date", nullable: false),
                    BatchNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ChildProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: true),
                    Provider = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduleEntryId = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VaccineName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vaccination_records", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "vaccination_schedule_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChildProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: true),
                    RecommendedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VaccinationRecordId = table.Column<Guid>(type: "uuid", nullable: true),
                    VaccineName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vaccination_schedule_entries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "wellness_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GoalId = table.Column<Guid>(type: "uuid", nullable: true),
                    MetricType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wellness_entries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_adherence_events_PatientId",
                table: "adherence_events",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_adherence_events_PatientId_Status",
                table: "adherence_events",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_adherence_events_ScheduleId_ScheduledAtUtc",
                table: "adherence_events",
                columns: new[] { "ScheduleId", "ScheduledAtUtc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_antenatal_checkup_schedule_entries_AntenatalRecordId",
                table: "antenatal_checkup_schedule_entries",
                column: "AntenatalRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_antenatal_checkup_schedule_entries_AntenatalRecordId_Recomm~",
                table: "antenatal_checkup_schedule_entries",
                columns: new[] { "AntenatalRecordId", "RecommendedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_antenatal_records_NextFetalMonitoringReminderAtUtc",
                table: "antenatal_records",
                column: "NextFetalMonitoringReminderAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_antenatal_records_NextReminderAtUtc",
                table: "antenatal_records",
                column: "NextReminderAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_antenatal_records_ObstetricDoctorId",
                table: "antenatal_records",
                column: "ObstetricDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_antenatal_records_PatientId",
                table: "antenatal_records",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_antenatal_records_PatientId_Status",
                table: "antenatal_records",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_birth_plans_AntenatalRecordId",
                table: "birth_plans",
                column: "AntenatalRecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_birth_plans_PatientId",
                table: "birth_plans",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_care_plans_DoctorId",
                table: "care_plans",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_care_plans_DoctorId_Status",
                table: "care_plans",
                columns: new[] { "DoctorId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_care_plans_PatientId",
                table: "care_plans",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_care_plans_PatientId_Status",
                table: "care_plans",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_care_plans_Status_NextReviewAt",
                table: "care_plans",
                columns: new[] { "Status", "NextReviewAt" });

            migrationBuilder.CreateIndex(
                name: "IX_child_profiles_GuardianId",
                table: "child_profiles",
                column: "GuardianId");

            migrationBuilder.CreateIndex(
                name: "IX_child_profiles_HealthRecordId",
                table: "child_profiles",
                column: "HealthRecordId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_consecutive_low_mood_prompts_PatientId",
                table: "consecutive_low_mood_prompts",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_consecutive_low_mood_prompts_PatientId_TriggeringMoodLogId",
                table: "consecutive_low_mood_prompts",
                columns: new[] { "PatientId", "TriggeringMoodLogId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_consecutive_missed_dose_alerts_PatientId_StreakEndScheduled~",
                table: "consecutive_missed_dose_alerts",
                columns: new[] { "PatientId", "StreakEndScheduledAtUtc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_consecutive_missed_dose_alerts_TriggeringAdherenceEventId",
                table: "consecutive_missed_dose_alerts",
                column: "TriggeringAdherenceEventId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_credit_line_transactions_CreditLineId",
                table: "credit_line_transactions",
                column: "CreditLineId");

            migrationBuilder.CreateIndex(
                name: "IX_credit_line_transactions_PatientId",
                table: "credit_line_transactions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_credit_line_transactions_RepaymentReminderSent_RepaymentDue~",
                table: "credit_line_transactions",
                columns: new[] { "RepaymentReminderSent", "RepaymentDueAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_disputes_CreatedAtUtc",
                table: "disputes",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_disputes_ReporterUserId_RespondentUserId",
                table: "disputes",
                columns: new[] { "ReporterUserId", "RespondentUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_disputes_Status",
                table: "disputes",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_emergency_alert_contact_deliveries_EmergencyAlertId",
                table: "emergency_alert_contact_deliveries",
                column: "EmergencyAlertId");

            migrationBuilder.CreateIndex(
                name: "IX_emergency_alert_contact_deliveries_EmergencyAlertId_NextOfK~",
                table: "emergency_alert_contact_deliveries",
                columns: new[] { "EmergencyAlertId", "NextOfKinContactId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_emergency_alerts_PatientId",
                table: "emergency_alerts",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_emergency_alerts_ResolvedAtUtc",
                table: "emergency_alerts",
                column: "ResolvedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_emergency_alerts_TriggeredAtUtc",
                table: "emergency_alerts",
                column: "TriggeredAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_growth_entries_ChildProfileId",
                table: "growth_entries",
                column: "ChildProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_growth_entries_ChildProfileId_RecordedAtUtc",
                table: "growth_entries",
                columns: new[] { "ChildProfileId", "RecordedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_health_goals_PatientId",
                table: "health_goals",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_health_goals_PatientId_MetricType_Status",
                table: "health_goals",
                columns: new[] { "PatientId", "MetricType", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_health_goals_PatientId_Status",
                table: "health_goals",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_instalment_payments_InstalmentPlanId",
                table: "instalment_payments",
                column: "InstalmentPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_instalment_payments_InstalmentPlanId_SequenceNumber",
                table: "instalment_payments",
                columns: new[] { "InstalmentPlanId", "SequenceNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_instalment_payments_PatientId",
                table: "instalment_payments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_instalment_payments_Status_DueReminderSent_DueDate",
                table: "instalment_payments",
                columns: new[] { "Status", "DueReminderSent", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_instalment_plans_PatientId",
                table: "instalment_plans",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_insurance_claims_InsurerCode_InsurerClaimReference",
                table: "insurance_claims",
                columns: new[] { "InsurerCode", "InsurerClaimReference" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_insurance_claims_PatientId",
                table: "insurance_claims",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_insurance_claims_PatientId_ClaimType_AppointmentId_Medicati~",
                table: "insurance_claims",
                columns: new[] { "PatientId", "ClaimType", "AppointmentId", "MedicationOrderId", "LabOrderId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_items_PharmacyId",
                table: "inventory_items",
                column: "PharmacyId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_items_PharmacyId_MedicationSku",
                table: "inventory_items",
                columns: new[] { "PharmacyId", "MedicationSku" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lab_orders_HealthRecordId",
                table: "lab_orders",
                column: "HealthRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_lab_orders_PatientId",
                table: "lab_orders",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_lab_partners_Code",
                table: "lab_partners",
                column: "Code",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_lab_partners_ContactEmail",
                table: "lab_partners",
                column: "ContactEmail",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_lab_partners_ContactPhone",
                table: "lab_partners",
                column: "ContactPhone",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_lab_partners_UserId",
                table: "lab_partners",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lab_results_LabOrderId",
                table: "lab_results",
                column: "LabOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_lab_results_LabPartnerCode_LabPartnerOrderReference",
                table: "lab_results",
                columns: new[] { "LabPartnerCode", "LabPartnerOrderReference" });

            migrationBuilder.CreateIndex(
                name: "IX_lab_results_PatientId",
                table: "lab_results",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_maternal_care_access_grants_AntenatalRecordId_DoctorId_Revo~",
                table: "maternal_care_access_grants",
                columns: new[] { "AntenatalRecordId", "DoctorId", "RevokedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_maternal_care_access_grants_PatientId",
                table: "maternal_care_access_grants",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_medication_dose_reminders_PatientId",
                table: "medication_dose_reminders",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_medication_dose_reminders_ScheduledAtUtc",
                table: "medication_dose_reminders",
                column: "ScheduledAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_medication_dose_reminders_ScheduleId_ScheduledAtUtc",
                table: "medication_dose_reminders",
                columns: new[] { "ScheduleId", "ScheduledAtUtc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_medication_orders_PatientId",
                table: "medication_orders",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_medication_orders_PharmacyId",
                table: "medication_orders",
                column: "PharmacyId");

            migrationBuilder.CreateIndex(
                name: "IX_medication_orders_PrescriptionId",
                table: "medication_orders",
                column: "PrescriptionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_medication_schedules_PatientId",
                table: "medication_schedules",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_medication_schedules_PatientId_Status",
                table: "medication_schedules",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_medication_schedules_PrescriptionId",
                table: "medication_schedules",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_mood_chart_sharing_consents_PatientId_TherapistId",
                table: "mood_chart_sharing_consents",
                columns: new[] { "PatientId", "TherapistId" });

            migrationBuilder.CreateIndex(
                name: "IX_mood_chart_sharing_consents_TherapistId",
                table: "mood_chart_sharing_consents",
                column: "TherapistId");

            migrationBuilder.CreateIndex(
                name: "IX_next_of_kin_contacts_PatientId",
                table: "next_of_kin_contacts",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_next_of_kin_notification_deliveries_NotificationType_Refere~",
                table: "next_of_kin_notification_deliveries",
                columns: new[] { "NotificationType", "ReferenceId", "NextOfKinContactId", "Channel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_next_of_kin_notification_deliveries_Status_NextRetryAtUtc",
                table: "next_of_kin_notification_deliveries",
                columns: new[] { "Status", "NextRetryAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_patient_credit_lines_PatientId",
                table: "patient_credit_lines",
                column: "PatientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_patient_insurance_policies_PatientId",
                table: "patient_insurance_policies",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_insurance_policies_PatientId_InsurerCode_PolicyNumb~",
                table: "patient_insurance_policies",
                columns: new[] { "PatientId", "InsurerCode", "PolicyNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pharmacies_ContactEmail",
                table: "pharmacies",
                column: "ContactEmail",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacies_ContactPhone",
                table: "pharmacies",
                column: "ContactPhone",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_pharmacies_UserId",
                table: "pharmacies",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_queue_entries_AppointmentId",
                table: "queue_entries",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_queue_entries_DoctorId_ArrivalStatus",
                table: "queue_entries",
                columns: new[] { "DoctorId", "ArrivalStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_queue_entries_PatientId",
                table: "queue_entries",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_radiology_reports_LabOrderId",
                table: "radiology_reports",
                column: "LabOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_radiology_reports_LabPartnerCode_LabPartnerOrderReference",
                table: "radiology_reports",
                columns: new[] { "LabPartnerCode", "LabPartnerOrderReference" });

            migrationBuilder.CreateIndex(
                name: "IX_radiology_reports_PatientId",
                table: "radiology_reports",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_referral_health_record_access_grants_DoctorId",
                table: "referral_health_record_access_grants",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_referral_health_record_access_grants_PatientId",
                table: "referral_health_record_access_grants",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_referral_health_record_access_grants_ReferralId",
                table: "referral_health_record_access_grants",
                column: "ReferralId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_referrals_PatientId",
                table: "referrals",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_referrals_PatientId_Status",
                table: "referrals",
                columns: new[] { "PatientId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_referrals_ReceivingDoctorId",
                table: "referrals",
                column: "ReceivingDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_referrals_ReferringDoctorId",
                table: "referrals",
                column: "ReferringDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_second_opinions_ConsultingDoctorId",
                table: "second_opinions",
                column: "ConsultingDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_second_opinions_PatientId",
                table: "second_opinions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_second_opinions_PatientId_ConsultingDoctorId_Status",
                table: "second_opinions",
                columns: new[] { "PatientId", "ConsultingDoctorId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_therapy_sessions_AppointmentId",
                table: "therapy_sessions",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_therapy_sessions_PatientId",
                table: "therapy_sessions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_therapy_sessions_TherapistId",
                table: "therapy_sessions",
                column: "TherapistId");

            migrationBuilder.CreateIndex(
                name: "IX_vaccination_records_ChildProfileId",
                table: "vaccination_records",
                column: "ChildProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_vaccination_records_PatientId",
                table: "vaccination_records",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_vaccination_records_ScheduleEntryId",
                table: "vaccination_records",
                column: "ScheduleEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_vaccination_schedule_entries_ChildProfileId",
                table: "vaccination_schedule_entries",
                column: "ChildProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_vaccination_schedule_entries_PatientId",
                table: "vaccination_schedule_entries",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_vaccination_schedule_entries_RecommendedDate_ReminderSentAt~",
                table: "vaccination_schedule_entries",
                columns: new[] { "RecommendedDate", "ReminderSentAtUtc", "CompletedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_wellness_entries_GoalId",
                table: "wellness_entries",
                column: "GoalId");

            migrationBuilder.CreateIndex(
                name: "IX_wellness_entries_PatientId",
                table: "wellness_entries",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_wellness_entries_PatientId_MetricType_RecordedAtUtc",
                table: "wellness_entries",
                columns: new[] { "PatientId", "MetricType", "RecordedAtUtc" });
        }
    }
}
