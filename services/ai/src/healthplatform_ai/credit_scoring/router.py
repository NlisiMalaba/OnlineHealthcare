"""FastAPI routes for credit scoring."""

from __future__ import annotations

from fastapi import APIRouter, Depends

from healthplatform_ai.credit_scoring.models import CreditScoreResponse, PaymentHistoryInput
from healthplatform_ai.credit_scoring.scoring import compute_credit_score
from healthplatform_ai.symptom_checker.auth import require_internal_api_key

router = APIRouter(prefix="/v1/credit-scoring", tags=["credit-scoring"])


@router.post(
    "/score",
    response_model=CreditScoreResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def score(request: PaymentHistoryInput) -> CreditScoreResponse:
    return compute_credit_score(request)
