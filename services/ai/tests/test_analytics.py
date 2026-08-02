"""Unit tests for analytics aggregations (including zero-data)."""

from __future__ import annotations

from datetime import date, datetime
from uuid import uuid4

import pytest

from healthplatform_ai.analytics.models import DateRangeRequest, DoctorScopedRequest
from healthplatform_ai.analytics.service import AnalyticsService


class EmptyAnalyticsSource:
    async def fetch_consultation_volume_rows(self, from_utc, to_utc_exclusive):
        return []

    async def fetch_revenue_rows(self, from_utc, to_utc_exclusive, doctor_id=None):
        return []

    async def fetch_user_growth_rows(self, from_utc, to_utc_exclusive):
        return []

    async def fetch_geographic_rows(self, from_utc, to_utc_exclusive):
        return []

    async def fetch_doctor_revenue_payment_rows(self, doctor_id, from_utc, to_utc_exclusive):
        return []

    async def fetch_doctor_active_patient_count(self, doctor_id):
        return 0

    async def fetch_doctor_first_appointment_dates(self, doctor_id):
        return []

    async def fetch_doctor_completed_consultation_dates(
        self, doctor_id, from_utc, to_utc_exclusive
    ):
        return []


class FixtureAnalyticsSource:
    async def fetch_consultation_volume_rows(self, from_utc, to_utc_exclusive):
        return [
            {
                "scheduled_at_utc": datetime(2026, 7, 1, 10, 0, 0),
                "status": "Completed",
                "consultation_type": "General",
                "appointment_type": "Virtual",
            },
            {
                "scheduled_at_utc": datetime(2026, 7, 1, 11, 0, 0),
                "status": "Completed",
                "consultation_type": "General",
                "appointment_type": "Virtual",
            },
        ]

    async def fetch_revenue_rows(self, from_utc, to_utc_exclusive, doctor_id=None):
        return [
            {
                "completed_at_utc": datetime(2026, 7, 2, 12, 0, 0),
                "currency": "USD",
                "amount_minor_units": 2500,
            }
        ]

    async def fetch_user_growth_rows(self, from_utc, to_utc_exclusive):
        return [
            {"created_at_utc": datetime(2026, 7, 3, 8, 0, 0), "entity_type": "patient"},
        ]

    async def fetch_geographic_rows(self, from_utc, to_utc_exclusive):
        return []

    async def fetch_doctor_revenue_payment_rows(self, doctor_id, from_utc, to_utc_exclusive):
        return [
            {
                "completed_at_utc": datetime(2026, 7, 2, 12, 0, 0),
                "currency": "USD",
                "amount_minor_units": 3000,
                "consultation_type": "General",
            },
            {
                "completed_at_utc": datetime(2026, 7, 2, 13, 0, 0),
                "currency": "USD",
                "amount_minor_units": 2000,
                "consultation_type": "Therapy",
            },
        ]

    async def fetch_doctor_active_patient_count(self, doctor_id):
        return 2

    async def fetch_doctor_first_appointment_dates(self, doctor_id):
        return [
            datetime(2026, 6, 1, 10, 0, 0),
            datetime(2026, 7, 4, 10, 0, 0),
        ]

    async def fetch_doctor_completed_consultation_dates(
        self, doctor_id, from_utc, to_utc_exclusive
    ):
        return [
            datetime(2026, 7, 1, 10, 0, 0),
            datetime(2026, 7, 1, 11, 0, 0),
            datetime(2026, 7, 5, 10, 0, 0),
        ]


# Feature: online-healthcare-platform, Task 31.8: analytics with zero-data state
@pytest.mark.asyncio
async def test_zero_data_returns_empty_series_and_zero_totals() -> None:
    service = AnalyticsService(EmptyAnalyticsSource())
    range_req = DateRangeRequest(from_date=date(2026, 7, 1), to_date=date(2026, 7, 31))
    doctor_req = DoctorScopedRequest(
        doctor_id=uuid4(), from_date=date(2026, 7, 1), to_date=date(2026, 7, 31)
    )

    assert (await service.consultation_volumes(range_req)).rows == []
    assert (await service.revenue(range_req)).rows == []
    assert (await service.user_growth(range_req)).rows == []
    assert (await service.geographic_distribution(range_req)).rows == []

    revenue = await service.doctor_revenue(doctor_req)
    assert revenue.total_earnings == []
    assert revenue.earnings_by_period == []

    patients = await service.doctor_patients(doctor_req)
    assert patients.total_active_patients == 0
    assert patients.new_patients_by_period == []
    assert patients.consultation_frequency == []


@pytest.mark.asyncio
async def test_fixture_rows_aggregate_expected_counts() -> None:
    service = AnalyticsService(FixtureAnalyticsSource())
    range_req = DateRangeRequest(from_date=date(2026, 7, 1), to_date=date(2026, 7, 31))
    doctor_req = DoctorScopedRequest(
        doctor_id=uuid4(), from_date=date(2026, 7, 1), to_date=date(2026, 7, 31)
    )

    volumes = await service.consultation_volumes(range_req)
    assert volumes.rows[0].appointment_count == 2

    revenue = await service.doctor_revenue(doctor_req)
    assert sum(item.total_amount_minor_units for item in revenue.total_earnings) == 5000
    assert len(revenue.earnings_by_consultation_type) == 2

    patients = await service.doctor_patients(doctor_req)
    assert patients.total_active_patients == 2
    assert sum(row.new_patient_count for row in patients.new_patients_by_period) == 1
    assert sum(row.consultation_count for row in patients.consultation_frequency) == 3
