"""Aggregation helpers for analytics (testable without Postgres)."""

from __future__ import annotations

from collections import defaultdict
from datetime import date, datetime, time, timedelta, timezone
from typing import Any, Protocol
from uuid import UUID

from healthplatform_ai.analytics.models import (
    ConsultationVolumeRow,
    DoctorConsultationFrequencyRow,
    DoctorConsultationTypeEarnings,
    DoctorCurrencyEarnings,
    DoctorNewPatientsRow,
    DoctorPatientAnalyticsResponse,
    DoctorPeriodEarnings,
    DoctorRevenueResponse,
    GeographicDistributionRow,
    RevenueRow,
    UserGrowthRow,
)


def utc_bounds(from_date: date, to_date: date) -> tuple[datetime, datetime]:
    start = datetime.combine(from_date, time.min, tzinfo=timezone.utc).replace(tzinfo=None)
    exclusive_end = datetime.combine(to_date, time.min, tzinfo=timezone.utc).replace(
        tzinfo=None
    ) + timedelta(days=1)
    return start, exclusive_end


class AnalyticsDataSource(Protocol):
    async def fetch_consultation_volume_rows(
        self, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[dict[str, Any]]: ...

    async def fetch_revenue_rows(
        self,
        from_utc: datetime,
        to_utc_exclusive: datetime,
        doctor_id: UUID | None = None,
    ) -> list[dict[str, Any]]: ...

    async def fetch_user_growth_rows(
        self, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[dict[str, Any]]: ...

    async def fetch_geographic_rows(
        self, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[dict[str, Any]]: ...

    async def fetch_doctor_revenue_payment_rows(
        self, doctor_id: UUID, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[dict[str, Any]]: ...

    async def fetch_doctor_active_patient_count(self, doctor_id: UUID) -> int: ...

    async def fetch_doctor_first_appointment_dates(
        self, doctor_id: UUID
    ) -> list[datetime]: ...

    async def fetch_doctor_completed_consultation_dates(
        self, doctor_id: UUID, from_utc: datetime, to_utc_exclusive: datetime
    ) -> list[datetime]: ...


def _as_date(value: datetime | date) -> date:
    return value.date() if isinstance(value, datetime) else value


def aggregate_consultation_volumes(raw: list[dict[str, Any]]) -> list[ConsultationVolumeRow]:
    buckets: dict[tuple[date, str, str, str], int] = defaultdict(int)
    for row in raw:
        period = _as_date(row["scheduled_at_utc"])
        buckets[
            (
                period,
                str(row["status"]).lower(),
                str(row["consultation_type"]).lower(),
                str(row.get("appointment_type") or "Both").lower(),
            )
        ] += 1
    return [
        ConsultationVolumeRow(
            period_date=key[0],
            status=key[1],
            consultation_type=key[2],
            appointment_type=key[3],
            appointment_count=count,
        )
        for key, count in sorted(buckets.items(), key=lambda i: (i[0][0], i[0][1], i[0][2]))
    ]


def aggregate_revenue(raw: list[dict[str, Any]]) -> list[RevenueRow]:
    buckets: dict[tuple[date, str], list[int]] = defaultdict(list)
    for row in raw:
        period = _as_date(row["completed_at_utc"])
        buckets[(period, str(row["currency"]).upper())].append(int(row["amount_minor_units"]))
    return [
        RevenueRow(
            period_date=key[0],
            currency=key[1],
            completed_transaction_count=len(amounts),
            total_amount_minor_units=sum(amounts),
        )
        for key, amounts in sorted(buckets.items(), key=lambda i: (i[0][0], i[0][1]))
    ]


def aggregate_user_growth(raw: list[dict[str, Any]]) -> list[UserGrowthRow]:
    buckets: dict[tuple[date, str], int] = defaultdict(int)
    for row in raw:
        buckets[(_as_date(row["created_at_utc"]), str(row["entity_type"]))] += 1
    return [
        UserGrowthRow(period_date=key[0], entity_type=key[1], registrations_count=count)
        for key, count in sorted(buckets.items(), key=lambda i: (i[0][0], i[0][1]))
    ]


def map_geographic_rows(raw: list[dict[str, Any]]) -> list[GeographicDistributionRow]:
    rows = [
        GeographicDistributionRow(
            entity_type=str(row["entity_type"]),
            entity_id=row["entity_id"] if isinstance(row["entity_id"], UUID) else UUID(str(row["entity_id"])),
            name=str(row["name"]),
            address=str(row["address"] or ""),
            latitude=float(row["latitude"]) if row.get("latitude") is not None else None,
            longitude=float(row["longitude"]) if row.get("longitude") is not None else None,
            completed_consultations_in_range=int(row.get("completed_consultations_in_range") or 0),
        )
        for row in raw
    ]
    return sorted(rows, key=lambda r: (r.entity_type, r.name))


def aggregate_doctor_revenue(
    doctor_id: UUID,
    from_date: date,
    to_date: date,
    raw: list[dict[str, Any]],
) -> DoctorRevenueResponse:
    by_currency: dict[str, list[int]] = defaultdict(list)
    by_period: dict[tuple[date, str], list[int]] = defaultdict(list)
    by_type: dict[tuple[str, str], list[int]] = defaultdict(list)

    for row in raw:
        currency = str(row["currency"]).upper()
        amount = int(row["amount_minor_units"])
        period = _as_date(row["completed_at_utc"])
        consultation_type = str(row.get("consultation_type") or "General").lower()
        by_currency[currency].append(amount)
        by_period[(period, currency)].append(amount)
        by_type[(consultation_type, currency)].append(amount)

    return DoctorRevenueResponse(
        doctor_id=doctor_id,
        from_date=from_date,
        to_date=to_date,
        total_earnings=[
            DoctorCurrencyEarnings(
                currency=currency,
                total_amount_minor_units=sum(amounts),
                completed_payment_count=len(amounts),
            )
            for currency, amounts in sorted(by_currency.items())
        ],
        earnings_by_period=[
            DoctorPeriodEarnings(
                period_date=key[0],
                currency=key[1],
                total_amount_minor_units=sum(amounts),
                completed_payment_count=len(amounts),
            )
            for key, amounts in sorted(by_period.items(), key=lambda i: (i[0][0], i[0][1]))
        ],
        earnings_by_consultation_type=[
            DoctorConsultationTypeEarnings(
                consultation_type=key[0],
                currency=key[1],
                total_amount_minor_units=sum(amounts),
                completed_payment_count=len(amounts),
            )
            for key, amounts in sorted(by_type.items(), key=lambda i: (i[0][0], i[0][1]))
        ],
    )


def aggregate_doctor_patients(
    doctor_id: UUID,
    from_date: date,
    to_date: date,
    from_utc: datetime,
    to_utc_exclusive: datetime,
    total_active_patients: int,
    first_appointment_dates: list[datetime],
    completed_consultation_dates: list[datetime],
) -> DoctorPatientAnalyticsResponse:
    new_by_period: dict[date, int] = defaultdict(int)
    for first_at in first_appointment_dates:
        if from_utc <= first_at < to_utc_exclusive:
            new_by_period[_as_date(first_at)] += 1

    freq_by_period: dict[date, int] = defaultdict(int)
    for completed_at in completed_consultation_dates:
        freq_by_period[_as_date(completed_at)] += 1

    return DoctorPatientAnalyticsResponse(
        doctor_id=doctor_id,
        from_date=from_date,
        to_date=to_date,
        total_active_patients=total_active_patients,
        new_patients_by_period=[
            DoctorNewPatientsRow(period_date=period, new_patient_count=count)
            for period, count in sorted(new_by_period.items())
        ],
        consultation_frequency=[
            DoctorConsultationFrequencyRow(period_date=period, consultation_count=count)
            for period, count in sorted(freq_by_period.items())
        ],
    )
