"""Symptom checker endpoint tests."""

from __future__ import annotations

from uuid import uuid4

import pytest
from fastapi.testclient import TestClient

from healthplatform_ai.main import app


@pytest.fixture
def client() -> TestClient:
    return TestClient(app)


# Feature: online-healthcare-platform, Task 31.8: symptom checker empty symptom list
def test_empty_symptoms_returns_422(client: TestClient) -> None:
    response = client.post(
        "/v1/symptom-checker/analyze",
        json={
            "patient_id": str(uuid4()),
            "symptoms": [],
            "language": "en",
        },
    )
    assert response.status_code == 422
    detail = response.json()["detail"]
    assert detail["code"] == "EMPTY_SYMPTOMS"


# Feature: online-healthcare-platform, Task 31.8: symptom checker empty symptom list
def test_whitespace_only_symptoms_returns_422(client: TestClient) -> None:
    response = client.post(
        "/v1/symptom-checker/analyze",
        json={
            "patient_id": str(uuid4()),
            "symptoms": ["  ", "\t"],
            "symptom_text": "   ",
            "language": "en",
        },
    )
    assert response.status_code == 422
    detail = response.json()["detail"]
    assert detail["code"] == "EMPTY_SYMPTOMS"


def test_chest_pain_recommends_cardiology(client: TestClient) -> None:
    response = client.post(
        "/v1/symptom-checker/analyze",
        json={
            "patient_id": str(uuid4()),
            "symptoms": ["chest pain", "palpitations"],
            "input_modality": "text",
            "language": "en",
        },
    )
    assert response.status_code == 200
    body = response.json()
    specialties = [item["specialty"] for item in body["recommended_specialists"]]
    assert "Cardiology" in specialties
    assert body["language"] == "en"
    assert "informational" in body["disclaimer"].lower() or "educational" in body["disclaimer"].lower()


def test_french_localization(client: TestClient) -> None:
    response = client.post(
        "/v1/symptom-checker/analyze",
        json={
            "patient_id": str(uuid4()),
            "symptoms": ["rash"],
            "language": "fr",
        },
    )
    assert response.status_code == 200
    body = response.json()
    assert body["language"] == "fr"
    assert any(c["name"] == "Dermatite" for c in body["possible_conditions"])
    assert "éducatif" in body["disclaimer"].lower() or "educatif" in body["disclaimer"].lower()


def test_voice_transcript_accepted(client: TestClient) -> None:
    response = client.post(
        "/v1/symptom-checker/analyze",
        json={
            "patient_id": str(uuid4()),
            "symptoms": [],
            "voice_transcript": "I have a sore throat and cough",
            "input_modality": "voice",
            "language": "en",
        },
    )
    assert response.status_code == 200
    body = response.json()
    assert body["possible_conditions"]
    specialties = [item["specialty"] for item in body["recommended_specialists"]]
    assert "General Practice" in specialties


def test_rejects_invalid_api_key(monkeypatch: pytest.MonkeyPatch, client: TestClient) -> None:
    monkeypatch.setenv("AI_INTERNAL_API_KEY", "expected-secret")
    response = client.post(
        "/v1/symptom-checker/analyze",
        headers={"X-Internal-Api-Key": "wrong"},
        json={
            "patient_id": str(uuid4()),
            "symptoms": ["fever"],
        },
    )
    assert response.status_code == 401
