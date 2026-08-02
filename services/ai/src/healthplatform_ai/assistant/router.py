"""FastAPI routes for AI assistant Q&A."""

from __future__ import annotations

from fastapi import APIRouter, Depends

from healthplatform_ai.assistant.models import AskAssistantRequest, AskAssistantResponse
from healthplatform_ai.assistant.service import answer_question
from healthplatform_ai.symptom_checker.auth import require_internal_api_key

router = APIRouter(prefix="/v1/assistant", tags=["assistant"])


@router.post(
    "/ask",
    response_model=AskAssistantResponse,
    dependencies=[Depends(require_internal_api_key)],
)
async def ask(request: AskAssistantRequest) -> AskAssistantResponse:
    return answer_question(request)
