"""Analytics orchestration service."""

from __future__ import annotations

from healthplatform_ai.analytics.models import (
    ConsultationVolumesResponse,
    DateRangeRequest,
    DoctorPatientAnalyticsResponse,
    DoctorRevenueResponse,
    DoctorScopedRequest,
    GeographicDistributionResponse,
    RevenueResponse,
    UserGrowthResponse,
)
from healthplatform_ai.analytics.queries import (
    AnalyticsDataSource,
    aggregate_consultation_volumes,
    aggregate_doctor_patients,
    aggregate_doctor_revenue,
    aggregate_revenue,
    aggregate_user_growth,
    map_geographic_rows,
    utc_bounds,
)


class AnalyticsService:
    def __init__(self, source: AnalyticsDataSource) -> None:
        self._source = source

    async def consultation_volumes(self, request: DateRangeRequest) -> ConsultationVolumesResponse:
        start, end = utc_bounds(request.from_date, request.to_date)
        raw = await self._source.fetch_consultation_volume_rows(start, end)
        return ConsultationVolumesResponse(rows=aggregate_consultation_volumes(raw))

    async def revenue(self, request: DateRangeRequest) -> RevenueResponse:
        start, end = utc_bounds(request.from_date, request.to_date)
        raw = await self._source.fetch_revenue_rows(start, end, request.doctor_id)
        return RevenueResponse(rows=aggregate_revenue(raw))

    async def user_growth(self, request: DateRangeRequest) -> UserGrowthResponse:
        start, end = utc_bounds(request.from_date, request.to_date)
        raw = await self._source.fetch_user_growth_rows(start, end)
        return UserGrowthResponse(rows=aggregate_user_growth(raw))

    async def geographic_distribution(
        self, request: DateRangeRequest
    ) -> GeographicDistributionResponse:
        start, end = utc_bounds(request.from_date, request.to_date)
        raw = await self._source.fetch_geographic_rows(start, end)
        return GeographicDistributionResponse(rows=map_geographic_rows(raw))

    async def doctor_revenue(self, request: DoctorScopedRequest) -> DoctorRevenueResponse:
        start, end = utc_bounds(request.from_date, request.to_date)
        raw = await self._source.fetch_doctor_revenue_payment_rows(
            request.doctor_id, start, end
        )
        return aggregate_doctor_revenue(
            request.doctor_id, request.from_date, request.to_date, raw
        )

    async def doctor_patients(self, request: DoctorScopedRequest) -> DoctorPatientAnalyticsResponse:
        start, end = utc_bounds(request.from_date, request.to_date)
        active = await self._source.fetch_doctor_active_patient_count(request.doctor_id)
        firsts = await self._source.fetch_doctor_first_appointment_dates(request.doctor_id)
        completed = await self._source.fetch_doctor_completed_consultation_dates(
            request.doctor_id, start, end
        )
        return aggregate_doctor_patients(
            request.doctor_id,
            request.from_date,
            request.to_date,
            start,
            end,
            active,
            firsts,
            completed,
        )
