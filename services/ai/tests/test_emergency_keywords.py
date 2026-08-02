"""Emergency keyword detection tests."""

from __future__ import annotations

import json
from uuid import uuid4

import httpx
import pytest
from fastapi.testclient import TestClient

from healthplatform_ai.main import app
from healthplatform_ai.nlp import keywords as keyword_config


@pytest.fixture
def client() -> TestClient:
    return TestClient(app)


@pytest.fixture(autouse=True)
def _reset_keyword_cache() -> None:
    keyword_config.clear_config_cache()
    yield
    keyword_config.clear_config_cache()


def test_detects_crisis_keyword(client: TestClient) -> None:
    response = client.post(
        "/v1/nlp/emergency-keywords/detect",
        json={"text": "I want to end my life", "source": "ai_assistant"},
    )
    assert response.status_code == 200
    body = response.json()
    assert body["detected"] is True
    assert body["crisis_protocol_trigger"] is True
    assert "end my life" in body["matched_keywords"]
    assert body["emergency_contact_options"]
    assert "emergency" in body["emergency_services_prompt"].lower()


def test_no_match_returns_not_detected(client: TestClient) -> None:
    response = client.post(
        "/v1/nlp/emergency-keywords/detect",
        json={"text": "I had a stressful day at work"},
    )
    assert response.status_code == 200
    body = response.json()
    assert body["detected"] is False
    assert body["crisis_protocol_trigger"] is False
    assert body["matched_keywords"] == []


def test_empty_text_not_detected(client: TestClient) -> None:
    response = client.post(
        "/v1/nlp/emergency-keywords/detect",
        json={"text": "   "},
    )
    assert response.status_code == 200
    body = response.json()
    assert body["detected"] is False


def test_env_keyword_override(monkeypatch: pytest.MonkeyPatch, client: TestClient) -> None:
    monkeypatch.setenv("EMERGENCY_KEYWORDS", json.dumps(["custom crisis phrase"]))
    keyword_config.clear_config_cache()

    response = client.post(
        "/v1/nlp/emergency-keywords/detect",
        json={"text": "This is a custom crisis phrase today"},
    )
    assert response.status_code == 200
    assert response.json()["detected"] is True


def test_callback_dispatched_when_notified(monkeypatch: pytest.MonkeyPatch, client: TestClient) -> None:
    patient_id = uuid4()
    captured: dict[str, object] = {}

    def handler(request: httpx.Request) -> httpx.Response:
        captured["url"] = str(request.url)
        captured["json"] = json.loads(request.content.decode())
        return httpx.Response(200, json={"ok": True})

    transport = httpx.MockTransport(handler)

    class FakeAsyncClient(httpx.AsyncClient):
        def __init__(self, *args, **kwargs):  # type: ignore[no-untyped-def]
            kwargs["transport"] = transport
            super().__init__(*args, **kwargs)

    monkeypatch.setenv(
        "MENTAL_HEALTH_CRISIS_CALLBACK_URL",
        "http://api.internal/api/v1/internal/mental-health/crisis-protocol/trigger",
    )
    monkeypatch.setenv("AI_INTERNAL_API_KEY", "test-key")
    monkeypatch.setattr("healthplatform_ai.nlp.callback.httpx.AsyncClient", FakeAsyncClient)

    response = client.post(
        "/v1/nlp/emergency-keywords/detect",
        headers={"X-Internal-Api-Key": "test-key"},
        json={
            "text": "I feel suicidal",
            "patient_id": str(patient_id),
            "source": "mood_log",
            "notify_mental_health": True,
        },
    )
    assert response.status_code == 200
    body = response.json()
    assert body["detected"] is True
    assert body["callback_dispatched"] is True
    assert captured["json"]["patient_id"] == str(patient_id)
    assert captured["json"]["source"] == "mood_log"
