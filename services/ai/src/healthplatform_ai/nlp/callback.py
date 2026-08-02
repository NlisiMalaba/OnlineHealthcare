"""HTTP callback from HealthPlatform.AI to Mental Health crisis trigger."""

from __future__ import annotations

import os
from uuid import UUID

import httpx
import structlog

from healthplatform_ai.nlp.models import CrisisInputSource

logger = structlog.get_logger(__name__)


async def dispatch_mental_health_callback(
    *,
    patient_id: UUID,
    source: CrisisInputSource,
    matched_keywords: list[str],
) -> bool:
    callback_url = os.environ.get("MENTAL_HEALTH_CRISIS_CALLBACK_URL", "").strip()
    if not callback_url:
        logger.warning("mental_health_callback_skipped", reason="callback_url_not_configured")
        return False

    api_key = os.environ.get("AI_INTERNAL_API_KEY", "").strip()
    headers: dict[str, str] = {"Content-Type": "application/json"}
    if api_key:
        headers["X-Internal-Api-Key"] = api_key

    payload = {
        "patient_id": str(patient_id),
        "source": source.value,
        "matched_keywords": matched_keywords,
    }

    try:
        async with httpx.AsyncClient(timeout=10.0) as client:
            response = await client.post(callback_url, json=payload, headers=headers)
            if response.is_success:
                return True
            logger.warning(
                "mental_health_callback_failed",
                status_code=response.status_code,
                patient_id=str(patient_id),
            )
            return False
    except httpx.HTTPError as exc:
        logger.warning(
            "mental_health_callback_error",
            error=str(exc),
            patient_id=str(patient_id),
        )
        return False
