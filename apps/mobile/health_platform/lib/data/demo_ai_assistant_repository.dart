import 'ai_assistant_repository.dart';
import 'ai_models.dart';

class DemoAiAssistantRepository implements AiAssistantRepository {
  static const _crisisKeywords = [
    'suicide',
    'suicidal',
    'kill myself',
    'end my life',
    'self-harm',
    'self harm',
    'want to die',
    'hurt myself',
    "can't go on",
    'cannot go on',
    'no reason to live',
  ];

  final _logs = <AiInteractionLogItem>[];

  CrisisProtocolResult _detectCrisis(String text) {
    final normalized = text.toLowerCase();
    final matched = _crisisKeywords.where(normalized.contains).toList();
    if (matched.isEmpty) {
      return const CrisisProtocolResult.notTriggered();
    }
    return const CrisisProtocolResult(
      triggered: true,
      emergencyServicesPrompt:
          'If you are in immediate danger, contact your local emergency services now.',
      helplines: [
        CrisisHelpline(
          name: '988 Suicide and Crisis Lifeline',
          phoneNumber: '988',
          websiteUrl: 'https://988lifeline.org',
        ),
        CrisisHelpline(
          name: 'Crisis Text Line',
          phoneNumber: '741741',
          websiteUrl: 'https://www.crisistextline.org',
        ),
        CrisisHelpline(name: 'Emergency Services', phoneNumber: '112'),
      ],
      mentalHealthContactsNotified: 1,
    );
  }

  bool _requiresClinicalJudgment(String question) {
    final q = question.toLowerCase();
    return q.contains('should i') ||
        q.contains('diagnose') ||
        q.contains('dosage') ||
        q.contains('prescribe') ||
        q.contains('treatment') ||
        q.contains('is it safe');
  }

  @override
  Future<AskAiAssistantResult> ask({
    required String question,
    String? language,
  }) async {
    final crisis = _detectCrisis(question);
    final clinical = _requiresClinicalJudgment(question);
    const disclaimer =
        'This information is for educational purposes only and is not a substitute for professional medical advice.';
    final answer = crisis.triggered
        ? 'I detected language that may indicate a crisis. Please use the emergency options below and contact local emergency services if you are in immediate danger.'
        : clinical
            ? 'I can share general health information from verified educational sources. For personal medical decisions, a licensed clinician should review your situation.'
            : 'Based on general health guidance: stay hydrated, rest, and monitor symptoms. Book a doctor visit if symptoms worsen or last more than a few days.';

    final result = AskAiAssistantResult(
      interactionId: 'ask-${DateTime.now().millisecondsSinceEpoch}',
      answer: answer,
      requiresClinicalJudgment: clinical || crisis.triggered,
      disclaimer: clinical || crisis.triggered ? disclaimer : null,
      consultDoctorRecommended: clinical || crisis.triggered,
      language: language ?? 'en',
      crisisProtocol: crisis,
    );

    _logs.insert(
      0,
      AiInteractionLogItem(
        id: result.interactionId,
        interactionType: 'ask',
        inputModality: 'text',
        language: result.language,
        createdAtUtc: DateTime.now().toUtc(),
        symptomText: question,
        disclaimer: result.disclaimer,
      ),
    );
    return result;
  }

  @override
  Future<SymptomCheckResult> runSymptomCheck({
    List<String> symptoms = const [],
    String? symptomText,
    String? voiceTranscript,
    AiInputModality inputModality = AiInputModality.text,
    String? language,
  }) async {
    final combined = [
      ...symptoms,
      if (symptomText != null) symptomText,
      if (voiceTranscript != null) voiceTranscript,
    ].join(' ');
    final crisis = _detectCrisis(combined);
    final hasFever = combined.toLowerCase().contains('fever');
    final hasChest = combined.toLowerCase().contains('chest');

    final conditions = <PossibleCondition>[
      if (hasChest)
        const PossibleCondition(code: 'chest_pain_eval', name: 'Chest symptoms needing urgent review', confidence: 0.72),
      if (hasFever)
        const PossibleCondition(code: 'viral_illness', name: 'Possible viral illness', confidence: 0.55),
      const PossibleCondition(
        code: 'general_unspecified',
        name: 'General symptoms requiring clinical review',
        confidence: 0.4,
      ),
    ];

    final specialists = <RecommendedSpecialist>[
      if (hasChest)
        const RecommendedSpecialist(
          specialty: 'Cardiology',
          reason: 'Chest-related symptoms should be assessed promptly.',
        ),
      const RecommendedSpecialist(
        specialty: 'General Practice',
        reason: 'A general practitioner can assess these symptoms and refer if needed.',
      ),
    ];

    final doctors = <RecommendedDoctor>[
      if (hasChest)
        const RecommendedDoctor(
          doctorId: 'doc-2',
          name: 'Dr. Farai Dube',
          specialty: 'Cardiology',
          averageRating: 4.6,
          totalReviews: 84,
          virtualFee: 45,
          physicalFee: 60,
          distanceKilometers: 5.1,
        ),
      const RecommendedDoctor(
        doctorId: 'doc-1',
        name: 'Dr. Chipo Ncube',
        specialty: 'General Practice',
        averageRating: 4.8,
        totalReviews: 126,
        virtualFee: 25,
        physicalFee: 35,
        distanceKilometers: 2.4,
      ),
    ];

    final result = SymptomCheckResult(
      interactionId: 'sx-${DateTime.now().millisecondsSinceEpoch}',
      possibleConditions: conditions,
      recommendedSpecialists: specialists,
      recommendedDoctors: doctors,
      disclaimer:
          'This information is for educational purposes only and is not a substitute for professional medical advice.',
      language: language ?? 'en',
      crisisProtocol: crisis,
    );

    _logs.insert(
      0,
      AiInteractionLogItem(
        id: result.interactionId,
        interactionType: 'symptom_check',
        inputModality: inputModality.name,
        language: result.language,
        createdAtUtc: DateTime.now().toUtc(),
        symptomText: symptomText ?? symptoms.join(', '),
        voiceTranscript: voiceTranscript,
        disclaimer: result.disclaimer,
      ),
    );
    return result;
  }

  @override
  Future<List<AiInteractionLogItem>> listInteractions() async => List.unmodifiable(_logs);
}
