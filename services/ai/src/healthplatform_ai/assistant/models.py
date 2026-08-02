"""Pydantic models for AI assistant ask endpoint."""

from __future__ import annotations

from uuid import UUID

from pydantic import BaseModel, Field, field_validator


class AskAssistantRequest(BaseModel):
    patient_id: UUID
    question: str = Field(min_length=1, max_length=4000)
    language: str = "en"

    @field_validator("question")
    @classmethod
    def strip_question(cls, value: str) -> str:
        cleaned = value.strip()
        if not cleaned:
            raise ValueError("Question is required.")
        return cleaned

    @field_validator("language")
    @classmethod
    def normalize_language(cls, value: str) -> str:
        normalized = value.strip().lower().replace("_", "-")
        if not normalized:
            return "en"
        return normalized.split("-", maxsplit=1)[0]


class AskAssistantResponse(BaseModel):
    answer: str
    requires_clinical_judgment: bool
    disclaimer: str | None
    consult_doctor_recommended: bool
    language: str
