using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPlatformConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "platform_configurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreditBalanceWarningThresholdPercent = table.Column<int>(type: "integer", nullable: false),
                    CreditDefaultRepaymentDueDays = table.Column<int>(type: "integer", nullable: false),
                    InstalmentMinimumExpenseMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    InstalmentLateFeeMinorUnits = table.Column<long>(type: "bigint", nullable: false),
                    InstalmentMaxInstalments = table.Column<int>(type: "integer", nullable: false),
                    InstalmentReminderLeadHours = table.Column<int>(type: "integer", nullable: false),
                    InstalmentMissedPaymentGraceHours = table.Column<int>(type: "integer", nullable: false),
                    EarlyCancellationWindowHours = table.Column<int>(type: "integer", nullable: false),
                    DefaultLateCancellationRetentionPercent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    UpdatedByAdminUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProhibitedContentTerms = table.Column<string>(type: "text", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_platform_configurations", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "platform_configurations");
        }
    }
}
