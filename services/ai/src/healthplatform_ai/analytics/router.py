"""FastAPI routes for analytics."""

from __future__ import annotations

from fastapi import APIRouter, Depends, HTTPException

from healthplatform_ai.analytics.db import database_url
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
from healthplatform_ai.analytics.postgres_source import PostgresAnalyticsDataSource
from healthplatform_ai.analytics.service import AnalyticsService
from healthplatform_ai.symptom_checker.auth import require_internal_api_key

router = APIRouter(prefix="/v1/analytics", tags=["analytics"])


def get_analytics_service() -> AnalyticsService:
    if database_url() is None:
        raise HTTPException(
            status_code=503,
            detail={
                "code": "ANALYTICS_DATABASE_UNAVAILABLE",
                "message": "Analytics database is not configured.",
            },
        )
    return AnalyticsService(PostgresAnalyticsDataSource())


@router.post(
    "/consultation-volumes",
    response_model=ConsultationVolumesResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def consultation_volumes(
    request: DateRangeRequest,
    service: AnalyticsService = Depends(get_analytics_service),
) -> ConsultationVolumesResponse:
    return await service.consultation_volumes(request)


@router.post(
    "/revenue",
    response_model=RevenueResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def revenue(
    request: DateRangeRequest,
    service: AnalyticsService = Depends(get_analytics_service),
) -> RevenueResponse:
    return await service.revenue(request)


@router.post(
    "/user-growth",
    response_model=UserGrowthResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def user_growth(
    request: DateRangeRequest,
    service: AnalyticsService = Depends(get_analytics_service),
) -> UserGrowthResponse:
    return await service.user_growth(request)


@router.post(
    "/geographic-distribution",
    response_model=GeographicDistributionResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def geographic_distribution(
    request: DateRangeRequest,
    service: AnalyticsService = Depends(get_analytics_service),
) -> GeographicDistributionResponse:
    return await service.geographic_distribution(request)


@router.post(
    "/doctor/revenue",
    response_model=DoctorRevenueResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def doctor_revenue(
    request: DoctorScopedRequest,
    service: AnalyticsService = Depends(get_analytics_service),
) -> DoctorRevenueResponse:
    return await service.doctor_revenue(request)


@router.post(
    "/doctor/patients",
    response_model=DoctorPatientAnalyticsResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def doctor_patients(
    request: DoctorScopedRequest,
    service: AnalyticsService = Depends(get_analytics_service),
) -> DoctorPatientAnalyticsResponse:
    return await service.doctor_patients(request)
