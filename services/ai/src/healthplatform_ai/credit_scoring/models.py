"""Pydantic models for credit scoring."""

from __future__ import annotations

from uuid import UUID

from pydantic import BaseModel, Field


class PaymentHistoryInput(BaseModel):
    patient_id: UUID
    completed_payment_count: int = Field(ge=0)
    failed_payment_count: int = Field(ge=0)
    missed_instalment_count: int = Field(ge=0)
    outstanding_balance_minor_units: int = Field(ge=0)
    current_credit_limit_minor_units: int = Field(ge=0)


class CreditScoreResponse(BaseModel):
    patient_id: UUID
    credit_score: int
    recommended_credit_limit_minor_units: int
