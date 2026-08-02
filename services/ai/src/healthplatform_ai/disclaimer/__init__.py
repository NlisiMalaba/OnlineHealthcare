"""Shared informational disclaimer and clinical-judgment detection."""

from __future__ import annotations

import json
import os
from functools import lru_cache
from pathlib import Path
from typing import Any


def _default_config_path() -> Path:
    return Path(__file__).resolve().parents[3] / "config" / "clinical_judgment.json"


@lru_cache(maxsize=1)
def load_clinical_judgment_config() -> dict[str, Any]:
    file_path = os.environ.get("CLINICAL_JUDGMENT_CONFIG_FILE", "").strip()
    path = Path(file_path) if file_path else _default_config_path()
    with path.open(encoding="utf-8") as handle:
        return json.load(handle)


def clear_clinical_judgment_config_cache() -> None:
    load_clinical_judgment_config.cache_clear()


def _resolve_language(language: str) -> str:
    primary = language.strip().lower().split("-", maxsplit=1)[0]
    return primary if primary in {"en", "fr"} else "en"


def _localized(value: str | dict[str, str], language: str) -> str:
    if isinstance(value, str):
        return value
    lang = _resolve_language(language)
    return value.get(lang) or value.get("en") or next(iter(value.values()), "")


def requires_clinical_judgment(text: str) -> bool:
    normalized = (text or "").strip().lower()
    if not normalized:
        return False
    phrases = [str(p).lower() for p in load_clinical_judgment_config().get("clinical_judgment_phrases", [])]
    return any(phrase in normalized for phrase in phrases)


def informational_disclaimer(language: str = "en") -> str:
    config = load_clinical_judgment_config()
    return _localized(config.get("disclaimer", ""), language)


def consult_doctor_recommendation(language: str = "en") -> str:
    config = load_clinical_judgment_config()
    return _localized(config.get("consult_doctor_recommendation", ""), language)
