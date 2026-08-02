"""Unit tests for deterministic credit scoring."""

from __future__ import annotations

from uuid import uuid4

import pytest
from fastapi.testclient import TestClient

from healthplatform_ai.credit_scoring.models import PaymentHistoryInput
from healthplatform_ai.credit_scoring.scoring import compute_credit_score
from healthplatform_ai.main import app


@pytest.fixture
def client() -> TestClient:
    return TestClient(app)


def _history(**overrides: object) -> PaymentHistoryInput:
    base = {
        "patient_id": uuid4(),
        "completed_payment_count": 0,
        "failed_payment_count": 0,
        "missed_instalment_count": 0,
        "outstanding_balance_minor_units": 0,
        "current_credit_limit_minor_units": 0,
    }
    base.update(overrides)
    return PaymentHistoryInput.model_validate(base)


# Feature: online-healthcare-platform, Task 31.8: credit score with no payment history
def test_empty_payment_history_returns_baseline_score() -> None:
    result = compute_credit_score(_history())
    assert result.credit_score == 500
    assert result.recommended_credit_limit_minor_units == 18_182


def test_strong_history_increases_score() -> None:
    result = compute_credit_score(_history(completed_payment_count=20))
    assert result.credit_score == 650
    assert result.recommended_credit_limit_minor_units == 31_818


def test_heavy_misses_decrease_score() -> None:
    result = compute_credit_score(
        _history(failed_payment_count=5, missed_instalment_count=4)
    )
    # 500 - 200 - 200 = 100 → clamped to 300
    assert result.credit_score == 300
    assert result.recommended_credit_limit_minor_units == 5_000


def test_outstanding_ratio_penalty() -> None:
    result = compute_credit_score(
        _history(
            outstanding_balance_minor_units=8_000,
            current_credit_limit_minor_units=10_000,
        )
    )
    # 500 - 80 = 420
    assert result.credit_score == 420


def test_same_input_produces_same_output() -> None:
    history = _history(completed_payment_count=3, failed_payment_count=1)
    first = compute_credit_score(history)
    second = compute_credit_score(history)
    assert first == second


def test_score_endpoint(client: TestClient) -> None:
    patient_id = str(uuid4())
    response = client.post(
        "/v1/credit-scoring/score",
        json={
            "patient_id": patient_id,
            "completed_payment_count": 0,
            "failed_payment_count": 0,
            "missed_instalment_count": 0,
            "outstanding_balance_minor_units": 0,
            "current_credit_limit_minor_units": 0,
        },
    )
    assert response.status_code == 200
    body = response.json()
    assert body["patient_id"] == patient_id
    assert body["credit_score"] == 500
