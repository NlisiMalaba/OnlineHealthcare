"""Localized strings for symptom checker responses (en + fr)."""

from __future__ import annotations

SUPPORTED_LANGUAGES = frozenset({"en", "fr"})

_DISCLAIMER: dict[str, str] = {
    "en": (
        "This information is for educational purposes only and is not a medical diagnosis. "
        "Please consult a qualified doctor for clinical advice."
    ),
    "fr": (
        "Ces informations sont fournies à titre éducatif uniquement et ne constituent pas "
        "un diagnostic médical. Veuillez consulter un médecin qualifié pour un avis clinique."
    ),
}

_CONDITION_NAMES: dict[str, dict[str, str]] = {
    "common_cold": {"en": "Common cold", "fr": "Rhume"},
    "influenza_like": {"en": "Influenza-like illness", "fr": "Syndrome grippal"},
    "migraine": {"en": "Migraine", "fr": "Migraine"},
    "tension_headache": {"en": "Tension headache", "fr": "Céphalée de tension"},
    "gastroenteritis": {"en": "Gastroenteritis", "fr": "Gastro-entérite"},
    "acid_reflux": {"en": "Acid reflux", "fr": "Reflux acide"},
    "allergic_rhinitis": {"en": "Allergic rhinitis", "fr": "Rhinite allergique"},
    "asthma_exacerbation": {"en": "Asthma exacerbation", "fr": "Exacerbation d'asthme"},
    "dermatitis": {"en": "Dermatitis", "fr": "Dermatite"},
    "chest_pain_cardiac": {"en": "Possible cardiac-related chest pain", "fr": "Douleur thoracique potentiellement cardiaque"},
    "musculoskeletal_pain": {"en": "Musculoskeletal pain", "fr": "Douleur musculo-squelettique"},
    "anxiety_symptoms": {"en": "Anxiety-related symptoms", "fr": "Symptômes liés à l'anxiété"},
    "conjunctivitis": {"en": "Conjunctivitis", "fr": "Conjonctivite"},
    "general_unspecified": {"en": "General symptoms requiring clinical review", "fr": "Symptômes généraux nécessitant un avis clinique"},
}

_SPECIALTY_NAMES: dict[str, dict[str, str]] = {
    "General Practice": {"en": "General Practice", "fr": "Médecine générale"},
    "Cardiology": {"en": "Cardiology", "fr": "Cardiologie"},
    "Dermatology": {"en": "Dermatology", "fr": "Dermatologie"},
    "Gastroenterology": {"en": "Gastroenterology", "fr": "Gastro-entérologie"},
    "Pulmonology": {"en": "Pulmonology", "fr": "Pneumologie"},
    "Neurology": {"en": "Neurology", "fr": "Neurologie"},
    "Orthopedics": {"en": "Orthopedics", "fr": "Orthopédie"},
    "Psychiatry": {"en": "Psychiatry", "fr": "Psychiatrie"},
    "Otolaryngology": {"en": "Otolaryngology", "fr": "ORL"},
    "Ophthalmology": {"en": "Ophthalmology", "fr": "Ophtalmologie"},
}

_SPECIALIST_REASONS: dict[str, dict[str, str]] = {
    "general": {
        "en": "A general practitioner can assess these symptoms and refer if needed.",
        "fr": "Un médecin généraliste peut évaluer ces symptômes et orienter si nécessaire.",
    },
    "cardiac": {
        "en": "Chest-related symptoms may need evaluation by a cardiologist.",
        "fr": "Les symptômes thoraciques peuvent nécessiter l'évaluation d'un cardiologue.",
    },
    "skin": {
        "en": "Skin symptoms are best reviewed by a dermatologist.",
        "fr": "Les symptômes cutanés sont mieux évalués par un dermatologue.",
    },
    "gi": {
        "en": "Digestive symptoms may benefit from gastroenterology review.",
        "fr": "Les symptômes digestifs peuvent bénéficier d'un avis en gastro-entérologie.",
    },
    "respiratory": {
        "en": "Breathing symptoms may need pulmonology assessment.",
        "fr": "Les symptômes respiratoires peuvent nécessiter une évaluation en pneumologie.",
    },
    "neuro": {
        "en": "Headache or neurological symptoms may need neurology review.",
        "fr": "Les céphalées ou symptômes neurologiques peuvent nécessiter un avis neurologique.",
    },
    "ortho": {
        "en": "Joint or muscle pain may need orthopedic assessment.",
        "fr": "Les douleurs articulaires ou musculaires peuvent nécessiter une évaluation orthopédique.",
    },
    "mental": {
        "en": "Mood or anxiety symptoms may benefit from psychiatry review.",
        "fr": "Les symptômes d'humeur ou d'anxiété peuvent bénéficier d'un avis psychiatrique.",
    },
    "ent": {
        "en": "Ear, nose, or throat symptoms may need ENT review.",
        "fr": "Les symptômes ORL peuvent nécessiter un avis spécialisé.",
    },
    "eye": {
        "en": "Eye symptoms may need ophthalmology assessment.",
        "fr": "Les symptômes oculaires peuvent nécessiter une évaluation ophtalmologique.",
    },
}


def resolve_language(language: str) -> str:
    primary = language.strip().lower().split("-", maxsplit=1)[0]
    return primary if primary in SUPPORTED_LANGUAGES else "en"


def disclaimer(language: str) -> str:
    lang = resolve_language(language)
    return _DISCLAIMER[lang]


def condition_name(code: str, language: str) -> str:
    lang = resolve_language(language)
    names = _CONDITION_NAMES.get(code)
    if names is None:
        return code
    return names.get(lang) or names["en"]


def specialty_label(specialty: str, language: str) -> str:
    lang = resolve_language(language)
    names = _SPECIALTY_NAMES.get(specialty)
    if names is None:
        return specialty
    return names.get(lang) or names["en"]


def specialist_reason(reason_key: str, language: str) -> str:
    lang = resolve_language(language)
    reasons = _SPECIALIST_REASONS.get(reason_key, _SPECIALIST_REASONS["general"])
    return reasons.get(lang) or reasons["en"]
