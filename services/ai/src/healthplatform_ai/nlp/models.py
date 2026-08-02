"""Pydantic models for emergency keyword detection."""

from __future__ import annotations

from enum import StrEnum
from uuid import UUID

from pydantic import BaseModel, Field


class CrisisInputSource(StrEnum):
    AI_ASSISTANT = "ai_assistant"
    MOOD_LOG = "mood_log"
    OTHER = "other"


class EmergencyKeywordDetectRequest(BaseModel):
    text: str = Field(default="")
    patient_id: UUID | None = None
    source: CrisisInputSource = CrisisInputSource.OTHER
    notify_mental_health: bool = False
    language: str = "en"


class EmergencyContactOption(BaseModel):
    name: str
    phone_number: str
    website_url: str | None = None


class EmergencyKeywordDetectResponse(BaseModel):
    detected: bool
    matched_keywords: list[str]
    crisis_protocol_trigger: bool
    emergency_services_prompt: str
    emergency_contact_options: list[EmergencyContactOption]
    callback_dispatched: bool = False
