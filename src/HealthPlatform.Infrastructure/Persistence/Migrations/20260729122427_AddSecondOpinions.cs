using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSecondOpinions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_health_records_PatientId",
                table: "health_records");

            migrationBuilder.AddColumn<Guid>(
                name: "ChildProfileId",
                table: "health_records",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "antenatal_checkup_schedule_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AntenatalRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    GestationalAgeWeeks = table.Column<int>(type: "integer", nullable: false),
                    RecommendedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CheckupEntryRef = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    EstimatedDueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    GestationalAgeWeeks = table.Column<int>(type: "integer", nullable: false),
                    ObstetricDoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    EntryRefs = table.Column<string>(type: "jsonb", nullable: false),
                    NextReminderAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FetalMonitoringReminderIntervalDays = table.Column<int>(type: "integer", nullable: true),
                    NextFetalMonitoringReminderAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastFetalMonitoringReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    AntenatalRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Condition = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Tasks = table.Column<string>(type: "jsonb", nullable: false),
                    MonitoringTargets = table.Column<string>(type: "jsonb", nullable: false),
                    ReviewIntervalDays = table.Column<int>(type: "integer", nullable: false),
                    NextReviewAt = table.Column<DateOnly>(type: "date", nullable: false),
                    ReviewReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    GuardianId = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    BloodType = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    KnownAllergies = table.Column<string[]>(type: "text[]", nullable: false),
                    HealthRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_child_profiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "growth_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChildProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    HeightCm = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    WeightKg = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: true),
                    MilestoneNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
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
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    MetricType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    TargetValue = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Unit = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CustomLabel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_health_goals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "maternal_care_access_grants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AntenatalRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    ShareAntenatalRecord = table.Column<bool>(type: "boolean", nullable: false),
                    ShareBirthPlan = table.Column<bool>(type: "boolean", nullable: false),
                    GrantedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_maternal_care_access_grants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "second_opinions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConsultingDoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    SharedSections = table.Column<string>(type: "jsonb", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DeclineReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ClinicalNotes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    AccessGrantedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AccessRevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_second_opinions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "vaccination_records",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChildProfileId = table.Column<Guid>(type: "uuid", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: true),
                    ScheduleEntryId = table.Column<Guid>(type: "uuid", nullable: true),
                    VaccineName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    AdministeredDate = table.Column<DateOnly>(type: "date", nullable: false),
                    BatchNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Provider = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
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
                    PatientId = table.Column<Guid>(type: "uuid", nullable: true),
                    VaccineName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    RecommendedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VaccinationRecordId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReminderSentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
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
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    GoalId = table.Column<Guid>(type: "uuid", nullable: true),
                    MetricType = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wellness_entries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_health_records_ChildProfileId",
                table: "health_records",
                column: "ChildProfileId",
                unique: true,
                filter: "\"ChildProfileId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_health_records_PatientId",
                table: "health_records",
                column: "PatientId",
                unique: true,
                filter: "\"ChildProfileId\" IS NULL");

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
                name: "IX_maternal_care_access_grants_AntenatalRecordId_DoctorId_Revo~",
                table: "maternal_care_access_grants",
                columns: new[] { "AntenatalRecordId", "DoctorId", "RevokedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_maternal_care_access_grants_PatientId",
                table: "maternal_care_access_grants",
                column: "PatientId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "growth_entries");

            migrationBuilder.DropTable(
                name: "health_goals");

            migrationBuilder.DropTable(
                name: "maternal_care_access_grants");

            migrationBuilder.DropTable(
                name: "second_opinions");

            migrationBuilder.DropTable(
                name: "vaccination_records");

            migrationBuilder.DropTable(
                name: "vaccination_schedule_entries");

            migrationBuilder.DropTable(
                name: "wellness_entries");

            migrationBuilder.DropIndex(
                name: "IX_health_records_ChildProfileId",
                table: "health_records");

            migrationBuilder.DropIndex(
                name: "IX_health_records_PatientId",
                table: "health_records");

            migrationBuilder.DropColumn(
                name: "ChildProfileId",
                table: "health_records");

            migrationBuilder.CreateIndex(
                name: "IX_health_records_PatientId",
                table: "health_records",
                column: "PatientId",
                unique: true);
        }
    }
}
