"""Answer patient questions and attach disclaimer when clinical judgment is required."""

from __future__ import annotations

from healthplatform_ai.assistant.models import AskAssistantRequest, AskAssistantResponse
from healthplatform_ai.disclaimer import (
    informational_disclaimer,
    requires_clinical_judgment,
)

_GENERAL_ANSWERS: dict[str, str] = {
    "en": (
        "I can share general health information from verified educational sources. "
        "For personal medical decisions, a licensed clinician should review your situation."
    ),
    "fr": (
        "Je peux partager des informations générales sur la santé provenant de sources éducatives vérifiées. "
        "Pour les décisions médicales personnelles, un clinicien agréé doit examiner votre situation."
    ),
}

_PLATFORM_ANSWERS: dict[str, str] = {
    "en": (
        "You can book appointments, manage prescriptions, and message care teams through the platform. "
        "Open the relevant section in the app or ask a support agent for navigation help."
    ),
    "fr": (
        "Vous pouvez prendre rendez-vous, gérer vos ordonnances et contacter les équipes de soins via la plateforme. "
        "Ouvrez la section concernée dans l'application ou demandez de l'aide à un agent d'assistance."
    ),
}

_PLATFORM_HINTS = (
    "book",
    "appointment",
    "login",
    "password",
    "how do i use",
    "platform",
    "app",
    "notification",
)


def answer_question(request: AskAssistantRequest) -> AskAssistantResponse:
    language = request.language if request.language in {"en", "fr"} else "en"
    clinical = requires_clinical_judgment(request.question)

    if clinical:
        answer = _GENERAL_ANSWERS[language]
        return AskAssistantResponse(
            answer=answer,
            requires_clinical_judgment=True,
            disclaimer=informational_disclaimer(language),
            consult_doctor_recommended=True,
            language=language,
        )

    lowered = request.question.lower()
    if any(hint in lowered for hint in _PLATFORM_HINTS):
        answer = _PLATFORM_ANSWERS[language]
    else:
        answer = _GENERAL_ANSWERS[language]

    return AskAssistantResponse(
        answer=answer,
        requires_clinical_judgment=False,
        disclaimer=None,
        consult_doctor_recommended=False,
        language=language,
    )
