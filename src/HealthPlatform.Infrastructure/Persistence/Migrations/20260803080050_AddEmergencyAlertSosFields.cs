using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmergencyAlertSosFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "emergency_alerts",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "emergency_alerts",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Outcome",
                table: "emergency_alerts",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedAtUtc",
                table: "emergency_alerts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ResolvedByActorId",
                table: "emergency_alerts",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RespondingParty",
                table: "emergency_alerts",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_emergency_alerts_ResolvedAtUtc",
                table: "emergency_alerts",
                column: "ResolvedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_emergency_alerts_ResolvedAtUtc",
                table: "emergency_alerts");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "emergency_alerts");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "emergency_alerts");

            migrationBuilder.DropColumn(
                name: "Outcome",
                table: "emergency_alerts");

            migrationBuilder.DropColumn(
                name: "ResolvedAtUtc",
                table: "emergency_alerts");

            migrationBuilder.DropColumn(
                name: "ResolvedByActorId",
                table: "emergency_alerts");

            migrationBuilder.DropColumn(
                name: "RespondingParty",
                table: "emergency_alerts");
        }
    }
}
