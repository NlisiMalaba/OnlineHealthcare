"""Load emergency keywords from configuration (never hard-coded in detection logic)."""

from __future__ import annotations

import json
import os
from functools import lru_cache
from pathlib import Path
from typing import Any


def _default_config_path() -> Path:
    # services/ai/config/emergency_keywords.json relative to package root
    return Path(__file__).resolve().parents[3] / "config" / "emergency_keywords.json"


def _resolve_language(language: str) -> str:
    primary = language.strip().lower().split("-", maxsplit=1)[0]
    return primary if primary in {"en", "fr"} else "en"


def _localized(value: str | dict[str, str], language: str) -> str:
    if isinstance(value, str):
        return value
    lang = _resolve_language(language)
    return value.get(lang) or value.get("en") or next(iter(value.values()), "")


@lru_cache(maxsize=1)
def load_emergency_config() -> dict[str, Any]:
    env_json = os.environ.get("EMERGENCY_KEYWORDS", "").strip()
    if env_json:
        parsed = json.loads(env_json)
        if isinstance(parsed, list):
            return {
                "keywords": [str(item).lower() for item in parsed],
                "emergency_services_prompt": {
                    "en": "If you are in immediate danger, contact your local emergency services now."
                },
                "helplines": [],
            }
        return parsed

    file_path = os.environ.get("EMERGENCY_KEYWORDS_FILE", "").strip()
    path = Path(file_path) if file_path else _default_config_path()
    with path.open(encoding="utf-8") as handle:
        return json.load(handle)


def clear_config_cache() -> None:
    load_emergency_config.cache_clear()


def get_keywords() -> list[str]:
    config = load_emergency_config()
    return [str(keyword).lower() for keyword in config.get("keywords", [])]


def get_emergency_services_prompt(language: str = "en") -> str:
    config = load_emergency_config()
    prompt = config.get("emergency_services_prompt", "")
    return _localized(prompt, language)


def get_helplines(language: str = "en") -> list[dict[str, str | None]]:
    config = load_emergency_config()
    helplines: list[dict[str, str | None]] = []
    for item in config.get("helplines", []):
        helplines.append(
            {
                "name": _localized(item.get("name", ""), language),
                "phone_number": str(item.get("phone_number", "")),
                "website_url": item.get("website_url"),
            }
        )
    return helplines
