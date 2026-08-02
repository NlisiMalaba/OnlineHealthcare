"""Postgres-backed analytics data source (read-only)."""

from __future__ import annotations

from datetime import datetime
from typing import Any
from uuid import UUID

from healthplatform_ai.analytics import db


def _records_to_dicts(records: list[Any]) -> list[dict[str, Any]]:
    return [dict(record) for record in records]


class PostgresAnalyticsDataSource:
    async def fetch_consultation_volume_rows(
        self, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[dict[str, Any]]:
        records = await db.fetch(
            """
            SELECT
                a."ScheduledAtUtc" AS scheduled_at_utc,
                a."Status" AS status,
                a."ConsultationType" AS consultation_type,
                COALESCE(s."AppointmentType", 'Both') AS appointment_type
            FROM appointments a
            LEFT JOIN doctor_availability_slots s ON s."Id" = a."SlotId"
            WHERE a."ScheduledAtUtc" >= $1
              AND a."ScheduledAtUtc" < $2
              AND a."Status" <> 'PendingPayment'
            """,
            from_utc,
            to_utc_exclusive,
        )
        return _records_to_dicts(records)

    async def fetch_revenue_rows(
        self,
        from_utc: datetime,
        to_utc_exclusive: datetime,
        doctor_id: UUID | None = None,
    ) -> list[dict[str, Any]]:
        if doctor_id is None:
            records = await db.fetch(
                """
                SELECT
                    p."CompletedAtUtc" AS completed_at_utc,
                    p."Currency" AS currency,
                    p."AmountMinorUnits" AS amount_minor_units
                FROM payments p
                WHERE p."Status" = 'Completed'
                  AND p."CompletedAtUtc" IS NOT NULL
                  AND p."CompletedAtUtc" >= $1
                  AND p."CompletedAtUtc" < $2
                """,
                from_utc,
                to_utc_exclusive,
            )
        else:
            records = await db.fetch(
                """
                SELECT
                    p."CompletedAtUtc" AS completed_at_utc,
                    p."Currency" AS currency,
                    p."AmountMinorUnits" AS amount_minor_units
                FROM payments p
                INNER JOIN appointments a ON a."Id" = p."AppointmentId"
                WHERE p."Status" = 'Completed'
                  AND p."CompletedAtUtc" IS NOT NULL
                  AND p."CompletedAtUtc" >= $1
                  AND p."CompletedAtUtc" < $2
                  AND a."DoctorId" = $3
                """,
                from_utc,
                to_utc_exclusive,
                doctor_id,
            )
        return _records_to_dicts(records)

    async def fetch_user_growth_rows(
        self, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[dict[str, Any]]:
        records = await db.fetch(
            """
            SELECT "CreatedAtUtc" AS created_at_utc, 'patient' AS entity_type
            FROM patients
            WHERE "CreatedAtUtc" >= $1 AND "CreatedAtUtc" < $2
              AND COALESCE("IsDeleted", false) = false
            UNION ALL
            SELECT "CreatedAtUtc" AS created_at_utc, 'doctor' AS entity_type
            FROM doctors
            WHERE "CreatedAtUtc" >= $1 AND "CreatedAtUtc" < $2
              AND COALESCE("IsDeleted", false) = false
            UNION ALL
            SELECT "CreatedAtUtc" AS created_at_utc, 'pharmacy' AS entity_type
            FROM pharmacies
            WHERE "CreatedAtUtc" >= $1 AND "CreatedAtUtc" < $2
              AND COALESCE("IsDeleted", false) = false
            UNION ALL
            SELECT "CreatedAtUtc" AS created_at_utc, 'lab_partner' AS entity_type
            FROM lab_partners
            WHERE "CreatedAtUtc" >= $1 AND "CreatedAtUtc" < $2
              AND COALESCE("IsDeleted", false) = false
            """,
            from_utc,
            to_utc_exclusive,
        )
        return _records_to_dicts(records)

    async def fetch_geographic_rows(
        self, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[dict[str, Any]]:
        records = await db.fetch(
            """
            SELECT
                'doctor' AS entity_type,
                d."Id" AS entity_id,
                d."FullName" AS name,
                d."ClinicAddress" AS address,
                d.clinic_latitude AS latitude,
                d.clinic_longitude AS longitude,
                COALESCE(c.completed_count, 0)::int AS completed_consultations_in_range
            FROM doctors d
            LEFT JOIN (
                SELECT "DoctorId" AS doctor_id, COUNT(*)::int AS completed_count
                FROM appointments
                WHERE "Status" = 'Completed'
                  AND "CompletedAtUtc" IS NOT NULL
                  AND "CompletedAtUtc" >= $1
                  AND "CompletedAtUtc" < $2
                GROUP BY "DoctorId"
            ) c ON c.doctor_id = d."Id"
            WHERE d.clinic_latitude IS NOT NULL
              AND COALESCE(d."IsDeleted", false) = false
            UNION ALL
            SELECT
                'pharmacy' AS entity_type,
                p."Id" AS entity_id,
                p."Name" AS name,
                p."Address" AS address,
                p.latitude AS latitude,
                p.longitude AS longitude,
                0 AS completed_consultations_in_range
            FROM pharmacies p
            WHERE p.latitude IS NOT NULL
              AND COALESCE(p."IsDeleted", false) = false
            UNION ALL
            SELECT
                'lab_partner' AS entity_type,
                l."Id" AS entity_id,
                l."Name" AS name,
                l."Address" AS address,
                l.latitude AS latitude,
                l.longitude AS longitude,
                0 AS completed_consultations_in_range
            FROM lab_partners l
            WHERE l.latitude IS NOT NULL
              AND COALESCE(l."IsDeleted", false) = false
            """,
            from_utc,
            to_utc_exclusive,
        )
        return _records_to_dicts(records)

    async def fetch_doctor_revenue_payment_rows(
        self, doctor_id: UUID, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[dict[str, Any]]:
        records = await db.fetch(
            """
            SELECT
                p."CompletedAtUtc" AS completed_at_utc,
                p."Currency" AS currency,
                p."AmountMinorUnits" AS amount_minor_units,
                a."ConsultationType" AS consultation_type
            FROM payments p
            INNER JOIN appointments a ON a."Id" = p."AppointmentId"
            WHERE p."Status" = 'Completed'
              AND p."CompletedAtUtc" IS NOT NULL
              AND p."CompletedAtUtc" >= $1
              AND p."CompletedAtUtc" < $2
              AND a."DoctorId" = $3
            """,
            from_utc,
            to_utc_exclusive,
            doctor_id,
        )
        return _records_to_dicts(records)

    async def fetch_doctor_active_patient_count(self, doctor_id: UUID) -> int:
        records = await db.fetch(
            """
            SELECT COUNT(DISTINCT a."PatientId")::int AS count
            FROM appointments a
            WHERE a."DoctorId" = $1
              AND a."Status" IN ('Confirmed', 'Completed')
            """,
            doctor_id,
        )
        return int(records[0]["count"]) if records else 0

    async def fetch_doctor_first_appointment_dates(self, doctor_id: UUID) -> list[datetime]:
        records = await db.fetch(
            """
            SELECT MIN(a."ScheduledAtUtc") AS first_at
            FROM appointments a
            WHERE a."DoctorId" = $1
              AND a."Status" IN ('Confirmed', 'Completed')
            GROUP BY a."PatientId"
            """,
            doctor_id,
        )
        return [record["first_at"] for record in records if record["first_at"] is not None]

    async def fetch_doctor_completed_consultation_dates(
        self, doctor_id: UUID, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[datetime]:
        records = await db.fetch(
            """
            SELECT a."CompletedAtUtc" AS completed_at
            FROM appointments a
            WHERE a."DoctorId" = $1
              AND a."Status" = 'Completed'
              AND a."CompletedAtUtc" IS NOT NULL
              AND a."CompletedAtUtc" >= $2
              AND a."CompletedAtUtc" < $3
            """,
            doctor_id,
            from_utc,
            to_utc_exclusive,
        )
        return [record["completed_at"] for record in records if record["completed_at"] is not None]
