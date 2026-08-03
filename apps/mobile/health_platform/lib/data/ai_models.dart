class CrisisHelpline {
  const CrisisHelpline({
    required this.name,
    required this.phoneNumber,
    this.websiteUrl,
  });

  final String name;
  final String phoneNumber;
  final String? websiteUrl;
}

class CrisisProtocolResult {
  const CrisisProtocolResult({
    required this.triggered,
    required this.emergencyServicesPrompt,
    required this.helplines,
    this.mentalHealthContactsNotified = 0,
  });

  const CrisisProtocolResult.notTriggered()
      : triggered = false,
        emergencyServicesPrompt = '',
        helplines = const [],
        mentalHealthContactsNotified = 0;

  final bool triggered;
  final String emergencyServicesPrompt;
  final List<CrisisHelpline> helplines;
  final int mentalHealthContactsNotified;
}

class PossibleCondition {
  const PossibleCondition({
    required this.code,
    required this.name,
    required this.confidence,
  });

  final String code;
  final String name;
  final double confidence;
}

class RecommendedSpecialist {
  const RecommendedSpecialist({
    required this.specialty,
    required this.reason,
  });

  final String specialty;
  final String reason;
}

class RecommendedDoctor {
  const RecommendedDoctor({
    required this.doctorId,
    required this.name,
    required this.specialty,
    required this.averageRating,
    required this.totalReviews,
    required this.virtualFee,
    required this.physicalFee,
    this.distanceKilometers,
  });

  final String doctorId;
  final String name;
  final String specialty;
  final double averageRating;
  final int totalReviews;
  final double virtualFee;
  final double physicalFee;
  final double? distanceKilometers;
}

class AskAiAssistantResult {
  const AskAiAssistantResult({
    required this.interactionId,
    required this.answer,
    required this.requiresClinicalJudgment,
    required this.consultDoctorRecommended,
    required this.language,
    required this.crisisProtocol,
    this.disclaimer,
  });

  final String interactionId;
  final String answer;
  final bool requiresClinicalJudgment;
  final String? disclaimer;
  final bool consultDoctorRecommended;
  final String language;
  final CrisisProtocolResult crisisProtocol;
}

class SymptomCheckResult {
  const SymptomCheckResult({
    required this.interactionId,
    required this.possibleConditions,
    required this.recommendedSpecialists,
    required this.recommendedDoctors,
    required this.disclaimer,
    required this.language,
    required this.crisisProtocol,
  });

  final String interactionId;
  final List<PossibleCondition> possibleConditions;
  final List<RecommendedSpecialist> recommendedSpecialists;
  final List<RecommendedDoctor> recommendedDoctors;
  final String disclaimer;
  final String language;
  final CrisisProtocolResult crisisProtocol;
}

class AiInteractionLogItem {
  const AiInteractionLogItem({
    required this.id,
    required this.interactionType,
    required this.inputModality,
    required this.language,
    required this.createdAtUtc,
    this.symptomText,
    this.voiceTranscript,
    this.disclaimer,
  });

  final String id;
  final String interactionType;
  final String inputModality;
  final String language;
  final DateTime createdAtUtc;
  final String? symptomText;
  final String? voiceTranscript;
  final String? disclaimer;
}

enum AiInputModality { text, voice }
