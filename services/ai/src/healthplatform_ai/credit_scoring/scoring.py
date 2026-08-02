"""
Pure deterministic credit scoring (Property 14 / Requirements 8.5).

Formula:
- Base score 500
- +15 per completed payment (cap +150)
- -40 per failed payment (cap -200)
- -50 per missed instalment (cap -200)
- Outstanding ratio penalty: if current_credit_limit > 0,
  subtract floor(outstanding/limit * 100) capped at 100
- Clamp score to [300, 850]
- Limit (minor units): max(5000, round((score - 300) / 550 * 50000))
  i.e. $50–$500 band; empty history uses score 500 → limit 10000 ($100)
"""

from __future__ import annotations

from healthplatform_ai.credit_scoring.models import CreditScoreResponse, PaymentHistoryInput

MIN_SCORE = 300
MAX_SCORE = 850
BASE_SCORE = 500
COMPLETED_PAYMENT_BONUS = 15
COMPLETED_PAYMENT_BONUS_CAP = 150
FAILED_PAYMENT_PENALTY = 40
FAILED_PAYMENT_PENALTY_CAP = 200
MISSED_INSTALMENT_PENALTY = 50
MISSED_INSTALMENT_PENALTY_CAP = 200
OUTSTANDING_RATIO_PENALTY_CAP = 100
MIN_LIMIT_MINOR_UNITS = 5_000
MAX_LIMIT_MINOR_UNITS = 50_000


def compute_credit_score(history: PaymentHistoryInput) -> CreditScoreResponse:
    """Pure function: same input always yields the same score and limit."""
    completed_bonus = min(
        history.completed_payment_count * COMPLETED_PAYMENT_BONUS,
        COMPLETED_PAYMENT_BONUS_CAP,
    )
    failed_penalty = min(
        history.failed_payment_count * FAILED_PAYMENT_PENALTY,
        FAILED_PAYMENT_PENALTY_CAP,
    )
    missed_penalty = min(
        history.missed_instalment_count * MISSED_INSTALMENT_PENALTY,
        MISSED_INSTALMENT_PENALTY_CAP,
    )

    outstanding_penalty = 0
    if history.current_credit_limit_minor_units > 0:
        ratio = history.outstanding_balance_minor_units / history.current_credit_limit_minor_units
        outstanding_penalty = min(int(ratio * 100), OUTSTANDING_RATIO_PENALTY_CAP)

    raw = BASE_SCORE + completed_bonus - failed_penalty - missed_penalty - outstanding_penalty
    score = max(MIN_SCORE, min(MAX_SCORE, raw))
    limit = _limit_from_score(score)

    return CreditScoreResponse(
        patient_id=history.patient_id,
        credit_score=score,
        recommended_credit_limit_minor_units=limit,
    )


def _limit_from_score(score: int) -> int:
    span = MAX_SCORE - MIN_SCORE
    scaled = round((score - MIN_SCORE) / span * MAX_LIMIT_MINOR_UNITS)
    return max(MIN_LIMIT_MINOR_UNITS, min(MAX_LIMIT_MINOR_UNITS, scaled))
