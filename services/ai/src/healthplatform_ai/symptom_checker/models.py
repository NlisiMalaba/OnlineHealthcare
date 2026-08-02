"""Pydantic request/response models for the symptom checker."""

from __future__ import annotations

from enum import StrEnum
from uuid import UUID

from pydantic import BaseModel, Field, field_validator, model_validator


class InputModality(StrEnum):
    TEXT = "text"
    VOICE = "voice"


class SymptomCheckRequest(BaseModel):
    patient_id: UUID
    symptoms: list[str] = Field(default_factory=list)
    symptom_text: str | None = None
    voice_transcript: str | None = None
    input_modality: InputModality = InputModality.TEXT
    language: str = "en"

    @field_validator("language")
    @classmethod
    def normalize_language(cls, value: str) -> str:
        normalized = value.strip().lower().replace("_", "-")
        if not normalized:
            return "en"
        # Accept en, en-US, fr, fr-FR → primary subtag
        return normalized.split("-", maxsplit=1)[0]

    @model_validator(mode="after")
    def require_symptom_content(self) -> SymptomCheckRequest:
        tokens = self.collected_tokens()
        if not tokens:
            raise ValueError("At least one symptom is required.")
        return self

    def collected_tokens(self) -> list[str]:
        tokens: list[str] = []
        for symptom in self.symptoms:
            cleaned = symptom.strip()
            if cleaned:
                tokens.append(cleaned)
        if self.symptom_text and self.symptom_text.strip():
            tokens.append(self.symptom_text.strip())
        if self.voice_transcript and self.voice_transcript.strip():
            tokens.append(self.voice_transcript.strip())
        return tokens


class PossibleCondition(BaseModel):
    code: str
    name: str
    confidence: float = Field(ge=0.0, le=1.0)


class RecommendedSpecialist(BaseModel):
    specialty: str
    reason: str


class SymptomCheckResponse(BaseModel):
    possible_conditions: list[PossibleCondition]
    recommended_specialists: list[RecommendedSpecialist]
    disclaimer: str
    requires_clinical_judgment: bool = True
    consult_doctor_recommended: bool = True
    language: str


class ErrorBody(BaseModel):
    code: str
    message: str
