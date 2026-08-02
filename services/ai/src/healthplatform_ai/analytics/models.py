"""Pydantic models for analytics endpoints."""

from __future__ import annotations

from datetime import date
from uuid import UUID

from pydantic import BaseModel, Field, model_validator


class DateRangeRequest(BaseModel):
    from_date: date
    to_date: date
    doctor_id: UUID | None = None

    @model_validator(mode="after")
    def validate_range(self) -> DateRangeRequest:
        if self.to_date < self.from_date:
            raise ValueError("to_date must be on or after from_date")
        return self


class DoctorScopedRequest(BaseModel):
    doctor_id: UUID
    from_date: date
    to_date: date

    @model_validator(mode="after")
    def validate_range(self) -> DoctorScopedRequest:
        if self.to_date < self.from_date:
            raise ValueError("to_date must be on or after from_date")
        return self


class ConsultationVolumeRow(BaseModel):
    period_date: date
    status: str
    consultation_type: str
    appointment_type: str
    appointment_count: int = Field(ge=0)


class ConsultationVolumesResponse(BaseModel):
    rows: list[ConsultationVolumeRow]


class RevenueRow(BaseModel):
    period_date: date
    currency: str
    completed_transaction_count: int = Field(ge=0)
    total_amount_minor_units: int = Field(ge=0)


class RevenueResponse(BaseModel):
    rows: list[RevenueRow]


class UserGrowthRow(BaseModel):
    period_date: date
    entity_type: str
    registrations_count: int = Field(ge=0)


class UserGrowthResponse(BaseModel):
    rows: list[UserGrowthRow]


class GeographicDistributionRow(BaseModel):
    entity_type: str
    entity_id: UUID
    name: str
    address: str
    latitude: float | None = None
    longitude: float | None = None
    completed_consultations_in_range: int = Field(ge=0)


class GeographicDistributionResponse(BaseModel):
    rows: list[GeographicDistributionRow]


class DoctorCurrencyEarnings(BaseModel):
    currency: str
    total_amount_minor_units: int = Field(ge=0)
    completed_payment_count: int = Field(ge=0)


class DoctorPeriodEarnings(BaseModel):
    period_date: date
    currency: str
    total_amount_minor_units: int = Field(ge=0)
    completed_payment_count: int = Field(ge=0)


class DoctorConsultationTypeEarnings(BaseModel):
    consultation_type: str
    currency: str
    total_amount_minor_units: int = Field(ge=0)
    completed_payment_count: int = Field(ge=0)


class DoctorRevenueResponse(BaseModel):
    doctor_id: UUID
    from_date: date
    to_date: date
    total_earnings: list[DoctorCurrencyEarnings]
    earnings_by_period: list[DoctorPeriodEarnings]
    earnings_by_consultation_type: list[DoctorConsultationTypeEarnings]


class DoctorNewPatientsRow(BaseModel):
    period_date: date
    new_patient_count: int = Field(ge=0)


class DoctorConsultationFrequencyRow(BaseModel):
    period_date: date
    consultation_count: int = Field(ge=0)


class DoctorPatientAnalyticsResponse(BaseModel):
    doctor_id: UUID
    from_date: date
    to_date: date
    total_active_patients: int = Field(ge=0)
    new_patients_by_period: list[DoctorNewPatientsRow]
    consultation_frequency: list[DoctorConsultationFrequencyRow]
