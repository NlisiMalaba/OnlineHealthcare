"""FastAPI routes for emergency keyword detection."""

from __future__ import annotations

from fastapi import APIRouter, Depends

from healthplatform_ai.nlp.callback import dispatch_mental_health_callback
from healthplatform_ai.nlp.models import EmergencyKeywordDetectRequest, EmergencyKeywordDetectResponse
from healthplatform_ai.nlp.service import detect_emergency_keywords
from healthplatform_ai.symptom_checker.auth import require_internal_api_key

router = APIRouter(prefix="/v1/nlp", tags=["nlp"])


@router.post(
    "/emergency-keywords/detect",
    response_model=EmergencyKeywordDetectResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def detect(request: EmergencyKeywordDetectRequest) -> EmergencyKeywordDetectResponse:
    result = detect_emergency_keywords(request)
    callback_dispatched = False

    if (
        result.detected
        and request.notify_mental_health
        and request.patient_id is not None
    ):
        callback_dispatched = await dispatch_mental_health_callback(
            patient_id=request.patient_id,
            source=request.source,
            matched_keywords=result.matched_keywords,
        )

    return result.model_copy(update={"callback_dispatched": callback_dispatched})
