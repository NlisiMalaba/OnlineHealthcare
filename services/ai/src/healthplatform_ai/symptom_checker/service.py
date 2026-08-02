"""Symptom checker analysis service."""

from __future__ import annotations

from healthplatform_ai.disclaimer import informational_disclaimer
from healthplatform_ai.symptom_checker import i18n
from healthplatform_ai.symptom_checker.knowledge_base import match_rules
from healthplatform_ai.symptom_checker.models import (
    PossibleCondition,
    RecommendedSpecialist,
    SymptomCheckRequest,
    SymptomCheckResponse,
)


def analyze_symptoms(request: SymptomCheckRequest) -> SymptomCheckResponse:
    language = i18n.resolve_language(request.language)
    matches = match_rules(request.collected_tokens())

    conditions = [
        PossibleCondition(
            code=rule.code,
            name=i18n.condition_name(rule.code, language),
            confidence=rule.confidence,
        )
        for rule in matches[:5]
    ]

    specialists: list[RecommendedSpecialist] = []
    seen_specialties: set[str] = set()
    for rule in matches:
        if rule.specialty in seen_specialties:
            continue
        seen_specialties.add(rule.specialty)
        specialists.append(
            RecommendedSpecialist(
                specialty=rule.specialty,
                reason=i18n.specialist_reason(rule.reason_key, language),
            )
        )
        if len(specialists) >= 3:
            break

    # Symptom triage always requires clinical judgment (req 14.4).
    return SymptomCheckResponse(
        possible_conditions=conditions,
        recommended_specialists=specialists,
        disclaimer=informational_disclaimer(language),
        requires_clinical_judgment=True,
        consult_doctor_recommended=True,
        language=language,
    )
