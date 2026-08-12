using HealthPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthPlatform.Infrastructure.Persistence.Migrations;

/// <summary>
/// Enforces append-only semantics on <c>audit_logs</c>: PostgreSQL triggers block UPDATE/DELETE
/// (including for the table owner), and a least-privilege runtime role is granted INSERT/SELECT only.
/// </summary>
[DbContext(typeof(ApplicationDbContext))]
[Migration("20260812140000_EnforceAuditLogAppendOnly")]
public partial class EnforceAuditLogAppendOnly : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            CREATE OR REPLACE FUNCTION prevent_audit_log_mutation()
            RETURNS trigger
            LANGUAGE plpgsql
            AS $$
            BEGIN
                RAISE EXCEPTION 'audit_logs is append-only: % is not allowed', TG_OP
                    USING ERRCODE = 'integrity_constraint_violation';
            END;
            $$;

            DROP TRIGGER IF EXISTS audit_logs_immutable_update ON audit_logs;
            CREATE TRIGGER audit_logs_immutable_update
                BEFORE UPDATE ON audit_logs
                FOR EACH ROW
                EXECUTE FUNCTION prevent_audit_log_mutation();

            DROP TRIGGER IF EXISTS audit_logs_immutable_delete ON audit_logs;
            CREATE TRIGGER audit_logs_immutable_delete
                BEFORE DELETE ON audit_logs
                FOR EACH ROW
                EXECUTE FUNCTION prevent_audit_log_mutation();

            DO $role$
            BEGIN
                IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'healthplatform_app') THEN
                    CREATE ROLE healthplatform_app NOINHERIT;
                END IF;
            END
            $role$;

            GRANT SELECT, INSERT ON TABLE audit_logs TO healthplatform_app;
            REVOKE UPDATE, DELETE, TRUNCATE ON TABLE audit_logs FROM healthplatform_app;
            REVOKE UPDATE, DELETE, TRUNCATE ON TABLE audit_logs FROM PUBLIC;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DROP TRIGGER IF EXISTS audit_logs_immutable_update ON audit_logs;
            DROP TRIGGER IF EXISTS audit_logs_immutable_delete ON audit_logs;
            DROP FUNCTION IF EXISTS prevent_audit_log_mutation();

            REVOKE ALL ON TABLE audit_logs FROM healthplatform_app;
            """);
    }
}
