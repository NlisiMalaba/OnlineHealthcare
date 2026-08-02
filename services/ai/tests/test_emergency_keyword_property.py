"""Property tests for emergency keyword detection (Property 26)."""

from __future__ import annotations

from hypothesis import given, settings, strategies as st

from healthplatform_ai.nlp import keywords as keyword_config
from healthplatform_ai.nlp.models import CrisisInputSource, EmergencyKeywordDetectRequest
from healthplatform_ai.nlp.service import detect_emergency_keywords

SAFE_PHRASES = (
    "Feeling tired but okay",
    "Had a stressful day at work",
    "Slight headache after lunch",
    "Feeling calm and rested",
    "Need help booking an appointment",
)

PREFIXES = ("", "Today I feel ", "I keep thinking I ", "Lately ")
SUFFIXES = ("", ".", " and I need help", " right now")


@st.composite
def crisis_input_text(draw: st.DrawFn) -> str:
    keyword = draw(st.sampled_from(keyword_config.get_keywords()))
    prefix = draw(st.sampled_from(PREFIXES))
    suffix = draw(st.sampled_from(SUFFIXES))
    return f"{prefix}{keyword}{suffix}"


@st.composite
def safe_input_text(draw: st.DrawFn) -> str:
    return draw(st.sampled_from(SAFE_PHRASES))


# Feature: online-healthcare-platform, Property 26: Emergency Keyword Detection
@given(text=crisis_input_text(), source=st.sampled_from(list(CrisisInputSource)))
@settings(max_examples=100)
def test_property_crisis_input_returns_emergency_options_or_protocol_trigger(
    text: str,
    source: CrisisInputSource,
) -> None:
    result = detect_emergency_keywords(
        EmergencyKeywordDetectRequest(text=text, source=source, language="en")
    )
    assert result.detected is True
    assert result.crisis_protocol_trigger is True
    assert result.matched_keywords
    assert result.emergency_contact_options
    assert result.emergency_services_prompt


# Feature: online-healthcare-platform, Property 26: Emergency Keyword Detection
@given(text=safe_input_text(), source=st.sampled_from(list(CrisisInputSource)))
@settings(max_examples=100)
def test_property_safe_input_does_not_trigger_crisis_protocol(
    text: str,
    source: CrisisInputSource,
) -> None:
    result = detect_emergency_keywords(
        EmergencyKeywordDetectRequest(text=text, source=source, language="en")
    )
    assert result.detected is False
    assert result.crisis_protocol_trigger is False
    assert result.matched_keywords == []
    assert result.emergency_contact_options == []
