import 'ai_models.dart';

abstract class AiAssistantRepository {
  Future<AskAiAssistantResult> ask({
    required String question,
    String? language,
  });

  Future<SymptomCheckResult> runSymptomCheck({
    List<String> symptoms = const [],
    String? symptomText,
    String? voiceTranscript,
    AiInputModality inputModality = AiInputModality.text,
    String? language,
  });

  Future<List<AiInteractionLogItem>> listInteractions();
}
