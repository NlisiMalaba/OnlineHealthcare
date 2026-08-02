"""Internal service-to-service authentication for HealthPlatform.AI."""

from __future__ import annotations

import os
import secrets

from fastapi import Header, HTTPException, status


def require_internal_api_key(
    x_internal_api_key: str | None = Header(default=None, alias="X-Internal-Api-Key"),
) -> None:
    expected = os.environ.get("AI_INTERNAL_API_KEY", "").strip()
    if not expected:
        # Dev-friendly: when unset, accept any non-empty key or missing key in local mode.
        # Production deployments must set AI_INTERNAL_API_KEY.
        if os.environ.get("AI_REQUIRE_API_KEY", "").strip().lower() in {"1", "true", "yes"}:
            raise HTTPException(
                status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
                detail={"code": "AI_AUTH_NOT_CONFIGURED", "message": "Internal API key is not configured."},
            )
        return

    if not x_internal_api_key or not secrets.compare_digest(x_internal_api_key, expected):
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail={"code": "UNAUTHORIZED", "message": "Invalid or missing internal API key."},
        )
