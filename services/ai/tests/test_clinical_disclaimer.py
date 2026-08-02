"""Tests for clinical-judgment disclaimer (req 14.4)."""

from __future__ import annotations

from uuid import uuid4

import pytest
from fastapi.testclient import TestClient

from healthplatform_ai.disclaimer import (
    clear_clinical_judgment_config_cache,
    informational_disclaimer,
    requires_clinical_judgment,
)
from healthplatform_ai.main import app


@pytest.fixture
def client() -> TestClient:
    return TestClient(app)


@pytest.fixture(autouse=True)
def _reset_config_cache() -> None:
    clear_clinical_judgment_config_cache()
    yield
    clear_clinical_judgment_config_cache()


@pytest.mark.parametrize(
    "question",
    [
        "Can you diagnose my rash?",
        "What dosage should I take?",
        "Is it safe to stop my medication?",
        "Do I need antibiotics for this?",
    ],
)
def test_clinical_questions_require_judgment(question: str) -> None:
    assert requires_clinical_judgment(question) is True


@pytest.mark.parametrize(
    "question",
    [
        "How do I book an appointment?",
        "Where are the notification settings?",
        "How do I use the platform app?",
    ],
)
def test_platform_questions_do_not_require_judgment(question: str) -> None:
    assert requires_clinical_judgment(question) is False


def test_ask_clinical_question_includes_disclaimer(client: TestClient) -> None:
    response = client.post(
        "/v1/assistant/ask",
        json={
            "patient_id": str(uuid4()),
            "question": "What dosage should I take for this pain?",
            "language": "en",
        },
    )
    assert response.status_code == 200
    body = response.json()
    assert body["requires_clinical_judgment"] is True
    assert body["consult_doctor_recommended"] is True
    assert body["disclaimer"]
    assert "informational" in body["disclaimer"].lower() or "educational" in body["disclaimer"].lower()
    assert "doctor" in body["disclaimer"].lower()


def test_ask_platform_question_omits_clinical_disclaimer(client: TestClient) -> None:
    response = client.post(
        "/v1/assistant/ask",
        json={
            "patient_id": str(uuid4()),
            "question": "How do I book an appointment?",
            "language": "en",
        },
    )
    assert response.status_code == 200
    body = response.json()
    assert body["requires_clinical_judgment"] is False
    assert body["disclaimer"] is None
    assert body["consult_doctor_recommended"] is False


def test_ask_clinical_question_french_disclaimer(client: TestClient) -> None:
    response = client.post(
        "/v1/assistant/ask",
        json={
            "patient_id": str(uuid4()),
            "question": "Can you diagnose this condition?",
            "language": "fr",
        },
    )
    assert response.status_code == 200
    body = response.json()
    assert body["requires_clinical_judgment"] is True
    assert "éducatif" in body["disclaimer"].lower() or "educatif" in body["disclaimer"].lower()


def test_symptom_check_always_includes_clinical_disclaimer(client: TestClient) -> None:
    response = client.post(
        "/v1/symptom-checker/analyze",
        json={
            "patient_id": str(uuid4()),
            "symptoms": ["fever"],
            "language": "en",
        },
    )
    assert response.status_code == 200
    body = response.json()
    assert body["requires_clinical_judgment"] is True
    assert body["consult_doctor_recommended"] is True
    assert body["disclaimer"] == informational_disclaimer("en")
