"""FastAPI routes for symptom checker."""

from __future__ import annotations

from fastapi import APIRouter, Depends, HTTPException, status
from pydantic import ValidationError

from healthplatform_ai.symptom_checker.auth import require_internal_api_key
from healthplatform_ai.symptom_checker.models import SymptomCheckRequest, SymptomCheckResponse
from healthplatform_ai.symptom_checker.service import analyze_symptoms

router = APIRouter(prefix="/v1/symptom-checker", tags=["symptom-checker"])


@router.post(
    "/analyze",
    response_model=SymptomCheckResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def analyze(request: SymptomCheckRequest) -> SymptomCheckResponse:
    try:
        # Re-validate collected tokens so empty lists with blank strings still 422
        if not request.collected_tokens():
            raise HTTPException(
                status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
                detail={
                    "code": "EMPTY_SYMPTOMS",
                    "message": "At least one symptom is required.",
                },
            )
        return analyze_symptoms(request)
    except ValidationError as exc:
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail={"code": "VALIDATION_ERROR", "message": str(exc)},
        ) from exc
