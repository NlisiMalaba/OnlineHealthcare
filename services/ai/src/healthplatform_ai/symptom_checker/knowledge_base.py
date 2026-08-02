"""Deterministic symptom → condition → specialty knowledge base."""

from __future__ import annotations

from dataclasses import dataclass


@dataclass(frozen=True, slots=True)
class ConditionRule:
    code: str
    keywords: frozenset[str]
    specialty: str
    reason_key: str
    confidence: float


# Keywords are matched as case-insensitive substrings against joined patient input.
RULES: tuple[ConditionRule, ...] = (
    ConditionRule(
        code="chest_pain_cardiac",
        keywords=frozenset({"chest pain", "chest tightness", "pressure in chest", "palpitation", "palpitations"}),
        specialty="Cardiology",
        reason_key="cardiac",
        confidence=0.82,
    ),
    ConditionRule(
        code="asthma_exacerbation",
        keywords=frozenset({"wheezing", "shortness of breath", "breathlessness", "difficulty breathing"}),
        specialty="Pulmonology",
        reason_key="respiratory",
        confidence=0.78,
    ),
    ConditionRule(
        code="allergic_rhinitis",
        keywords=frozenset({"runny nose", "sneezing", "itchy nose", "hay fever"}),
        specialty="Otolaryngology",
        reason_key="ent",
        confidence=0.7,
    ),
    ConditionRule(
        code="common_cold",
        keywords=frozenset({"sore throat", "cough", "congested", "congestion", "cold"}),
        specialty="General Practice",
        reason_key="general",
        confidence=0.65,
    ),
    ConditionRule(
        code="influenza_like",
        keywords=frozenset({"fever", "chills", "body aches", "flu"}),
        specialty="General Practice",
        reason_key="general",
        confidence=0.68,
    ),
    ConditionRule(
        code="migraine",
        keywords=frozenset({"migraine", "throbbing headache", "light sensitivity", "aura"}),
        specialty="Neurology",
        reason_key="neuro",
        confidence=0.75,
    ),
    ConditionRule(
        code="tension_headache",
        keywords=frozenset({"headache", "head pain", "head ache"}),
        specialty="Neurology",
        reason_key="neuro",
        confidence=0.6,
    ),
    ConditionRule(
        code="gastroenteritis",
        keywords=frozenset({"diarrhea", "diarrhoea", "vomiting", "nausea", "stomach cramps"}),
        specialty="Gastroenterology",
        reason_key="gi",
        confidence=0.72,
    ),
    ConditionRule(
        code="acid_reflux",
        keywords=frozenset({"heartburn", "acid reflux", "indigestion"}),
        specialty="Gastroenterology",
        reason_key="gi",
        confidence=0.7,
    ),
    ConditionRule(
        code="dermatitis",
        keywords=frozenset({"rash", "itchy skin", "hives", "eczema"}),
        specialty="Dermatology",
        reason_key="skin",
        confidence=0.74,
    ),
    ConditionRule(
        code="musculoskeletal_pain",
        keywords=frozenset({"back pain", "joint pain", "knee pain", "muscle pain", "sprain"}),
        specialty="Orthopedics",
        reason_key="ortho",
        confidence=0.7,
    ),
    ConditionRule(
        code="anxiety_symptoms",
        keywords=frozenset({"anxiety", "panic", "worried", "unable to sleep", "insomnia"}),
        specialty="Psychiatry",
        reason_key="mental",
        confidence=0.7,
    ),
    ConditionRule(
        code="conjunctivitis",
        keywords=frozenset({"red eye", "itchy eyes", "eye discharge", "pink eye"}),
        specialty="Ophthalmology",
        reason_key="eye",
        confidence=0.73,
    ),
)

DEFAULT_CONDITION = ConditionRule(
    code="general_unspecified",
    keywords=frozenset(),
    specialty="General Practice",
    reason_key="general",
    confidence=0.4,
)


def match_rules(tokens: list[str]) -> list[ConditionRule]:
    haystack = " ".join(token.lower() for token in tokens)
    matched: list[ConditionRule] = []
    for rule in RULES:
        if any(keyword in haystack for keyword in rule.keywords):
            matched.append(rule)
    if not matched:
        return [DEFAULT_CONDITION]
    # Highest confidence first; keep distinct condition codes
    matched.sort(key=lambda rule: rule.confidence, reverse=True)
    seen: set[str] = set()
    unique: list[ConditionRule] = []
    for rule in matched:
        if rule.code in seen:
            continue
        seen.add(rule.code)
        unique.append(rule)
    return unique
