"""Property tests for credit score determinism (Property 14)."""

from __future__ import annotations

from hypothesis import given, settings, strategies as st

from healthplatform_ai.credit_scoring.models import PaymentHistoryInput
from healthplatform_ai.credit_scoring.scoring import compute_credit_score


@st.composite
def payment_history_strategy(draw: st.DrawFn) -> PaymentHistoryInput:
    return PaymentHistoryInput(
        patient_id=draw(st.uuids()),
        completed_payment_count=draw(st.integers(min_value=0, max_value=50)),
        failed_payment_count=draw(st.integers(min_value=0, max_value=50)),
        missed_instalment_count=draw(st.integers(min_value=0, max_value=50)),
        outstanding_balance_minor_units=draw(st.integers(min_value=0, max_value=1_000_000)),
        current_credit_limit_minor_units=draw(st.integers(min_value=0, max_value=1_000_000)),
    )


# Feature: online-healthcare-platform, Property 14: Credit Score Determinism
@given(payment_history=payment_history_strategy())
@settings(max_examples=100)
def test_credit_score_determinism(payment_history: PaymentHistoryInput) -> None:
    score_1 = compute_credit_score(payment_history)
    score_2 = compute_credit_score(payment_history)
    assert score_1 == score_2


# Feature: online-healthcare-platform, Property 14: Credit Score Determinism
@given(payment_history=payment_history_strategy())
@settings(max_examples=100)
def test_credit_score_determinism_across_repeated_calls(
    payment_history: PaymentHistoryInput,
) -> None:
    """Same input → same output across multiple calls in one test run (P14)."""
    results = [compute_credit_score(payment_history) for _ in range(5)]
    assert all(result == results[0] for result in results)
