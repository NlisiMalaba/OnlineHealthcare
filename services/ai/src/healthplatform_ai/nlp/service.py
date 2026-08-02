"""Emergency keyword matching service."""

from __future__ import annotations

from healthplatform_ai.nlp import keywords as keyword_config
from healthplatform_ai.nlp.models import (
    EmergencyContactOption,
    EmergencyKeywordDetectRequest,
    EmergencyKeywordDetectResponse,
)


def detect_emergency_keywords(request: EmergencyKeywordDetectRequest) -> EmergencyKeywordDetectResponse:
    text = (request.text or "").strip()
    language = request.language.strip().lower().split("-", maxsplit=1)[0] or "en"

    if not text:
        return EmergencyKeywordDetectResponse(
            detected=False,
            matched_keywords=[],
            crisis_protocol_trigger=False,
            emergency_services_prompt="",
            emergency_contact_options=[],
            callback_dispatched=False,
        )

    normalized = text.lower()
    matched = [keyword for keyword in keyword_config.get_keywords() if keyword in normalized]
    detected = len(matched) > 0

    if not detected:
        return EmergencyKeywordDetectResponse(
            detected=False,
            matched_keywords=[],
            crisis_protocol_trigger=False,
            emergency_services_prompt="",
            emergency_contact_options=[],
            callback_dispatched=False,
        )

    contacts = [
        EmergencyContactOption(
            name=str(item["name"]),
            phone_number=str(item["phone_number"]),
            website_url=item.get("website_url"),
        )
        for item in keyword_config.get_helplines(language)
    ]

    return EmergencyKeywordDetectResponse(
        detected=True,
        matched_keywords=matched,
        crisis_protocol_trigger=True,
        emergency_services_prompt=keyword_config.get_emergency_services_prompt(language),
        emergency_contact_options=contacts,
        callback_dispatched=False,
    )
