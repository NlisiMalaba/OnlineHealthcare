import 'dart:convert';

import 'package:http/http.dart' as http;

import '../core/api_exception.dart';
import '../core/app_config.dart';
import '../core/session/auth_session.dart';
import 'ai_assistant_repository.dart';
import 'ai_models.dart';

class HttpAiAssistantRepository implements AiAssistantRepository {
  HttpAiAssistantRepository({
    required AuthSession session,
    http.Client? client,
  })  : _session = session,
        _client = client ?? http.Client();

  final AuthSession _session;
  final http.Client _client;

  Uri _uri(String path, [Map<String, String>? query]) =>
      Uri.parse('${AppConfig.apiBaseUrl}$path').replace(queryParameters: query);

  Map<String, String> get _headers => {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
        if (_session.accessToken != null) 'Authorization': 'Bearer ${_session.accessToken}',
      };

  Future<Map<String, dynamic>> _jsonMap(http.Response response) async {
    if (response.statusCode >= 400) {
      throw _toApiException(response);
    }
    if (response.body.isEmpty) return {};
    return jsonDecode(response.body) as Map<String, dynamic>;
  }

  Future<List<dynamic>> _jsonList(http.Response response) async {
    if (response.statusCode >= 400) {
      throw _toApiException(response);
    }
    return jsonDecode(response.body) as List<dynamic>;
  }

  ApiException _toApiException(http.Response response) {
    String message = 'Request failed (${response.statusCode})';
    String? code;
    try {
      final body = jsonDecode(response.body) as Map<String, dynamic>;
      final error = body['error'] as Map<String, dynamic>?;
      message = error?['message'] as String? ?? message;
      code = error?['code'] as String?;
    } catch (_) {}
    return ApiException(message, statusCode: response.statusCode, code: code);
  }

  String _asString(dynamic value) => value?.toString() ?? '';

  CrisisProtocolResult _mapCrisis(Map<String, dynamic>? raw) {
    if (raw == null || raw['triggered'] != true) {
      return const CrisisProtocolResult.notTriggered();
    }
    final helplines = (raw['helplines'] as List<dynamic>? ?? []).map((item) {
      final map = item as Map<String, dynamic>;
      return CrisisHelpline(
        name: _asString(map['name']),
        phoneNumber: _asString(map['phoneNumber']),
        websiteUrl: map['websiteUrl'] as String?,
      );
    }).toList();
    return CrisisProtocolResult(
      triggered: true,
      emergencyServicesPrompt: _asString(raw['emergencyServicesPrompt']),
      helplines: helplines,
      mentalHealthContactsNotified: raw['mentalHealthContactsNotified'] as int? ?? 0,
    );
  }

  @override
  Future<AskAiAssistantResult> ask({
    required String question,
    String? language,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/ai-assistant/ask'),
        headers: _headers,
        body: jsonEncode({
          'question': question,
          'language': language,
        }),
      ),
    );
    return AskAiAssistantResult(
      interactionId: _asString(body['interactionId']),
      answer: _asString(body['answer']),
      requiresClinicalJudgment: body['requiresClinicalJudgment'] as bool? ?? false,
      disclaimer: body['disclaimer'] as String?,
      consultDoctorRecommended: body['consultDoctorRecommended'] as bool? ?? false,
      language: _asString(body['language']).isEmpty ? 'en' : _asString(body['language']),
      crisisProtocol: _mapCrisis(body['crisisProtocol'] as Map<String, dynamic>?),
    );
  }

  @override
  Future<SymptomCheckResult> runSymptomCheck({
    List<String> symptoms = const [],
    String? symptomText,
    String? voiceTranscript,
    AiInputModality inputModality = AiInputModality.text,
    String? language,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/ai-assistant/symptom-check'),
        headers: _headers,
        body: jsonEncode({
          'symptoms': symptoms,
          'symptomText': symptomText,
          'voiceTranscript': voiceTranscript,
          'inputModality': inputModality.name,
          'language': language,
        }),
      ),
    );

    return SymptomCheckResult(
      interactionId: _asString(body['interactionId']),
      possibleConditions: (body['possibleConditions'] as List<dynamic>? ?? []).map((raw) {
        final item = raw as Map<String, dynamic>;
        return PossibleCondition(
          code: _asString(item['code']),
          name: _asString(item['name']),
          confidence: (item['confidence'] as num?)?.toDouble() ?? 0,
        );
      }).toList(),
      recommendedSpecialists: (body['recommendedSpecialists'] as List<dynamic>? ?? []).map((raw) {
        final item = raw as Map<String, dynamic>;
        return RecommendedSpecialist(
          specialty: _asString(item['specialty']),
          reason: _asString(item['reason']),
        );
      }).toList(),
      recommendedDoctors: (body['recommendedDoctors'] as List<dynamic>? ?? []).map((raw) {
        final item = raw as Map<String, dynamic>;
        return RecommendedDoctor(
          doctorId: _asString(item['doctorId']),
          name: _asString(item['name']),
          specialty: _asString(item['specialty']),
          averageRating: (item['averageRating'] as num?)?.toDouble() ?? 0,
          totalReviews: item['totalReviews'] as int? ?? 0,
          virtualFee: (item['virtualFee'] as num?)?.toDouble() ?? 0,
          physicalFee: (item['physicalFee'] as num?)?.toDouble() ?? 0,
          distanceKilometers: (item['distanceKilometers'] as num?)?.toDouble(),
        );
      }).toList(),
      disclaimer: _asString(body['disclaimer']),
      language: _asString(body['language']).isEmpty ? 'en' : _asString(body['language']),
      crisisProtocol: _mapCrisis(body['crisisProtocol'] as Map<String, dynamic>?),
    );
  }

  @override
  Future<List<AiInteractionLogItem>> listInteractions() async {
    final list = await _jsonList(
      await _client.get(_uri('/api/v1/ai-assistant/interactions'), headers: _headers),
    );
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return AiInteractionLogItem(
        id: _asString(item['id']),
        interactionType: _asString(item['interactionType']),
        inputModality: _asString(item['inputModality']),
        language: _asString(item['language']),
        createdAtUtc:
            DateTime.tryParse(item['createdAtUtc']?.toString() ?? '') ?? DateTime.now().toUtc(),
        symptomText: item['symptomText'] as String?,
        voiceTranscript: item['voiceTranscript'] as String?,
        disclaimer: item['disclaimer'] as String?,
      );
    }).toList();
  }
}
