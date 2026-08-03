import 'dart:convert';

import 'package:http/http.dart' as http;

import '../core/api_exception.dart';
import '../core/app_config.dart';
import '../core/session/auth_session.dart';
import 'ai_models.dart';
import 'specialty_care_repository.dart';
import 'specialty_models.dart';

class HttpSpecialtyCareRepository implements SpecialtyCareRepository {
  HttpSpecialtyCareRepository({
    required AuthSession session,
    http.Client? client,
  })  : _session = session,
        _client = client ?? http.Client();

  final AuthSession _session;
  final http.Client _client;
  AntenatalRecordItem? _cachedAntenatal;
  final _localSecondOpinions = <SecondOpinionItem>[];

  Uri _uri(String path, [Map<String, String>? query]) =>
      Uri.parse('${AppConfig.apiBaseUrl}$path').replace(queryParameters: query);

  Map<String, String> get _headers => {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
        if (_session.accessToken != null) 'Authorization': 'Bearer ${_session.accessToken}',
      };

  Future<Map<String, dynamic>> _jsonMap(http.Response response) async {
    if (response.statusCode >= 400) throw _toApiException(response);
    if (response.body.isEmpty) return {};
    return jsonDecode(response.body) as Map<String, dynamic>;
  }

  Future<List<dynamic>> _jsonList(http.Response response) async {
    if (response.statusCode >= 400) throw _toApiException(response);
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

  String _s(dynamic v) => v?.toString() ?? '';

  CrisisProtocolResult _mapCrisis(Map<String, dynamic>? raw) {
    if (raw == null || raw['triggered'] != true) {
      return const CrisisProtocolResult.notTriggered();
    }
    return CrisisProtocolResult(
      triggered: true,
      emergencyServicesPrompt: _s(raw['emergencyServicesPrompt']),
      helplines: (raw['helplines'] as List<dynamic>? ?? []).map((item) {
        final map = item as Map<String, dynamic>;
        return CrisisHelpline(
          name: _s(map['name']),
          phoneNumber: _s(map['phoneNumber']),
          websiteUrl: map['websiteUrl'] as String?,
        );
      }).toList(),
      mentalHealthContactsNotified: raw['mentalHealthContactsNotified'] as int? ?? 0,
    );
  }

  @override
  Future<List<HealthGoalItem>> listHealthGoals() async {
    final list = await _jsonList(await _client.get(_uri('/api/v1/wellness/goals'), headers: _headers));
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return HealthGoalItem(
        id: _s(item['id']),
        metricType: _s(item['metricType']),
        targetValue: (item['targetValue'] as num?)?.toDouble() ?? 0,
        unit: _s(item['unit']),
        status: _s(item['status']),
        customLabel: item['customLabel'] as String?,
      );
    }).toList();
  }

  @override
  Future<HealthGoalItem> createHealthGoal({
    required String metricType,
    required double targetValue,
    String? unit,
    String? customLabel,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/wellness/goals'),
        headers: _headers,
        body: jsonEncode({
          'metricType': metricType,
          'targetValue': targetValue,
          'unit': unit,
          'customLabel': customLabel,
        }),
      ),
    );
    return HealthGoalItem(
      id: _s(body['id']),
      metricType: _s(body['metricType']),
      targetValue: (body['targetValue'] as num?)?.toDouble() ?? targetValue,
      unit: _s(body['unit']),
      status: _s(body['status']),
      customLabel: body['customLabel'] as String?,
    );
  }

  @override
  Future<WellnessEntryItem> recordWellnessEntry({
    required String metricType,
    required double value,
    String? goalId,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/wellness/entries'),
        headers: _headers,
        body: jsonEncode({
          'metricType': metricType,
          'value': value,
          'goalId': goalId,
        }),
      ),
    );
    return WellnessEntryItem(
      id: _s(body['id']),
      metricType: _s(body['metricType']),
      value: (body['value'] as num?)?.toDouble() ?? value,
      recordedAtUtc: DateTime.tryParse(_s(body['recordedAtUtc'])) ?? DateTime.now().toUtc(),
      goalId: body['goalId']?.toString(),
      goalProgress: (body['goalProgress'] as List<dynamic>? ?? []).map((raw) {
        final item = raw as Map<String, dynamic>;
        return GoalProgressItem(
          goalId: _s(item['goalId']),
          metricType: _s(item['metricType']),
          targetValue: (item['targetValue'] as num?)?.toDouble() ?? 0,
          currentValue: (item['currentValue'] as num?)?.toDouble() ?? 0,
          unit: _s(item['unit']),
          progressPercent: (item['progressPercent'] as num?)?.toDouble() ?? 0,
          isAchieved: item['isAchieved'] as bool? ?? false,
          customLabel: item['customLabel'] as String?,
        );
      }).toList(),
    );
  }

  @override
  Future<List<WellnessEntryItem>> listWellnessEntries({String? metricType}) async {
    final list = await _jsonList(
      await _client.get(
        _uri('/api/v1/wellness/entries', {
          if (metricType != null) 'metricType': metricType,
        }),
        headers: _headers,
      ),
    );
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return WellnessEntryItem(
        id: _s(item['id']),
        metricType: _s(item['metricType']),
        value: (item['value'] as num?)?.toDouble() ?? 0,
        recordedAtUtc: DateTime.tryParse(_s(item['recordedAtUtc'])) ?? DateTime.now().toUtc(),
        goalId: item['goalId']?.toString(),
      );
    }).toList();
  }

  @override
  Future<List<CarePlanItem>> listCarePlans() async {
    final list = await _jsonList(await _client.get(_uri('/api/v1/wellness/care-plans'), headers: _headers));
    return list.map(_mapCarePlan).toList();
  }

  CarePlanItem _mapCarePlan(dynamic raw) {
    final item = raw as Map<String, dynamic>;
    final progress = item['progress'] as Map<String, dynamic>? ?? {};
    return CarePlanItem(
      id: _s(item['id']),
      condition: _s(item['condition']),
      status: _s(item['status']),
      percentComplete: (progress['percentComplete'] as num?)?.toDouble() ?? 0,
      nextReviewAt: DateTime.tryParse(_s(item['nextReviewAt'])) ?? DateTime.now().toUtc(),
      tasks: (item['tasks'] as List<dynamic>? ?? []).map((t) {
        final task = t as Map<String, dynamic>;
        return CarePlanTaskItem(
          id: _s(task['id']),
          title: _s(task['title']),
          description: task['description'] as String?,
          dueDate: DateTime.tryParse(_s(task['dueDate'])) ?? DateTime.now().toUtc(),
          isCompleted: task['isCompleted'] as bool? ?? false,
        );
      }).toList(),
    );
  }

  @override
  Future<CarePlanItem> completeCarePlanTask({
    required String carePlanId,
    required String taskId,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/wellness/care-plans/$carePlanId/tasks/$taskId/complete'),
        headers: _headers,
        body: '{}',
      ),
    );
    return _mapCarePlan(body);
  }

  @override
  Future<MoodLogSubmitResult> createMoodLog({
    required int rating,
    String? notes,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/mental-health/mood-logs'),
        headers: _headers,
        body: jsonEncode({'rating': rating, 'notes': notes}),
      ),
    );
    final mood = body['moodLog'] as Map<String, dynamic>? ?? body;
    final log = MoodLogItem(
      id: _s(mood['id']),
      rating: mood['rating'] as int? ?? rating,
      loggedAtUtc: DateTime.tryParse(_s(mood['loggedAtUtc'])) ?? DateTime.now().toUtc(),
      notes: mood['notes'] as String?,
    );
    final logs = await listMoodLogs();
    final lastThree = logs.take(3).toList();
    final prompt = lastThree.length == 3 && lastThree.every((m) => m.rating == 1);
    return MoodLogSubmitResult(
      moodLog: log,
      crisisProtocol: _mapCrisis(body['crisisProtocol'] as Map<String, dynamic>?),
      promptTherapyBooking: prompt,
    );
  }

  @override
  Future<List<MoodLogItem>> listMoodLogs() async {
    final list =
        await _jsonList(await _client.get(_uri('/api/v1/mental-health/mood-logs'), headers: _headers));
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return MoodLogItem(
        id: _s(item['id']),
        rating: item['rating'] as int? ?? 0,
        loggedAtUtc: DateTime.tryParse(_s(item['loggedAtUtc'])) ?? DateTime.now().toUtc(),
        notes: item['notes'] as String?,
      );
    }).toList();
  }

  @override
  Future<List<({DateTime at, int rating})>> getMoodChart() async {
    final body = await _jsonMap(
      await _client.get(_uri('/api/v1/mental-health/mood-logs/chart'), headers: _headers),
    );
    return (body['dataPoints'] as List<dynamic>? ?? []).map((raw) {
      final item = raw as Map<String, dynamic>;
      return (
        at: DateTime.tryParse(_s(item['loggedAtUtc'])) ?? DateTime.now().toUtc(),
        rating: item['rating'] as int? ?? 0,
      );
    }).toList();
  }

  @override
  Future<AntenatalRecordItem> createAntenatalRecord({
    required DateTime estimatedDueDate,
    required int gestationalAgeWeeks,
    required String obstetricDoctorId,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/maternal/antenatal-records'),
        headers: _headers,
        body: jsonEncode({
          'estimatedDueDate': estimatedDueDate.toIso8601String().split('T').first,
          'gestationalAgeWeeks': gestationalAgeWeeks,
          'obstetricDoctorId': obstetricDoctorId,
        }),
      ),
    );
    final record = _mapAntenatal(body);
    _cachedAntenatal = record;
    return record;
  }

  AntenatalRecordItem _mapAntenatal(Map<String, dynamic> body) {
    return AntenatalRecordItem(
      id: _s(body['id']),
      estimatedDueDate: DateTime.tryParse(_s(body['estimatedDueDate'])) ?? DateTime.now().toUtc(),
      gestationalAgeWeeks: body['gestationalAgeWeeks'] as int? ?? 0,
      obstetricDoctorId: _s(body['obstetricDoctorId']),
      status: _s(body['status']),
      nextReminderAtUtc: body['nextReminderAtUtc'] != null
          ? DateTime.tryParse(_s(body['nextReminderAtUtc']))
          : null,
      recommendedCheckups: (body['recommendedCheckups'] as List<dynamic>? ?? []).map((raw) {
        final item = raw as Map<String, dynamic>;
        return AntenatalCheckupItem(
          id: _s(item['id']),
          gestationalAgeWeeks: item['gestationalAgeWeeks'] as int? ?? 0,
          recommendedDate: DateTime.tryParse(_s(item['recommendedDate'])) ?? DateTime.now().toUtc(),
          description: _s(item['description']),
        );
      }).toList(),
    );
  }

  @override
  Future<AntenatalRecordItem?> getCurrentAntenatalRecord() async => _cachedAntenatal;

  @override
  Future<BirthPlanItem> upsertBirthPlan({
    required String antenatalRecordId,
    String? labourPreferences,
    String? deliveryMethod,
    String? painManagement,
    String? postnatalCare,
    bool create = false,
  }) async {
    final payload = jsonEncode({
      'labourPreferences': labourPreferences,
      'deliveryMethod': deliveryMethod,
      'painManagement': painManagement,
      'postnatalCare': postnatalCare,
    });
    final response = create
        ? await _client.post(
            _uri('/api/v1/maternal/antenatal-records/$antenatalRecordId/birth-plan'),
            headers: _headers,
            body: payload,
          )
        : await _client.put(
            _uri('/api/v1/maternal/antenatal-records/$antenatalRecordId/birth-plan'),
            headers: _headers,
            body: payload,
          );
    final body = await _jsonMap(response);
    final content = body['content'] as Map<String, dynamic>? ?? body;
    return BirthPlanItem(
      id: _s(body['id']),
      antenatalRecordId: antenatalRecordId,
      labourPreferences: content['labourPreferences'] as String?,
      deliveryMethod: content['deliveryMethod'] as String?,
      painManagement: content['painManagement'] as String?,
      postnatalCare: content['postnatalCare'] as String?,
    );
  }

  @override
  Future<BirthPlanItem?> getBirthPlan(String antenatalRecordId) async {
    try {
      final body = await _jsonMap(
        await _client.get(
          _uri('/api/v1/maternal/antenatal-records/$antenatalRecordId/birth-plan'),
          headers: _headers,
        ),
      );
      final content = body['content'] as Map<String, dynamic>? ?? body;
      return BirthPlanItem(
        id: _s(body['id']),
        antenatalRecordId: antenatalRecordId,
        labourPreferences: content['labourPreferences'] as String?,
        deliveryMethod: content['deliveryMethod'] as String?,
        painManagement: content['painManagement'] as String?,
        postnatalCare: content['postnatalCare'] as String?,
      );
    } on ApiException catch (e) {
      if (e.statusCode == 404) return null;
      rethrow;
    }
  }

  @override
  Future<List<ChildProfileItem>> listChildProfiles() async {
    final list =
        await _jsonList(await _client.get(_uri('/api/v1/maternal/child-profiles'), headers: _headers));
    return list.map(_mapChild).toList();
  }

  ChildProfileItem _mapChild(dynamic raw) {
    final item = raw as Map<String, dynamic>;
    return ChildProfileItem(
      id: _s(item['id']),
      fullName: _s(item['fullName']),
      dateOfBirth: DateTime.tryParse(_s(item['dateOfBirth'])) ?? DateTime.now().toUtc(),
      bloodType: item['bloodType'] as String?,
      knownAllergies: (item['knownAllergies'] as List<dynamic>? ?? []).map((a) => a.toString()).toList(),
      healthRecordId: _s(item['healthRecordId']),
    );
  }

  @override
  Future<ChildProfileItem> createChildProfile({
    required String fullName,
    required DateTime dateOfBirth,
    String? bloodType,
    List<String> knownAllergies = const [],
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/maternal/child-profiles'),
        headers: _headers,
        body: jsonEncode({
          'fullName': fullName,
          'dateOfBirth': dateOfBirth.toIso8601String().split('T').first,
          'bloodType': bloodType,
          'knownAllergies': knownAllergies,
        }),
      ),
    );
    return _mapChild(body);
  }

  @override
  Future<GrowthEntryItem> recordGrowthEntry({
    required String childProfileId,
    double? heightCm,
    double? weightKg,
    String? milestoneNote,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/maternal/child-profiles/$childProfileId/growth-entries'),
        headers: _headers,
        body: jsonEncode({
          'heightCm': heightCm,
          'weightKg': weightKg,
          'milestoneNote': milestoneNote,
        }),
      ),
    );
    return GrowthEntryItem(
      id: _s(body['id']),
      childProfileId: childProfileId,
      heightCm: (body['heightCm'] as num?)?.toDouble(),
      weightKg: (body['weightKg'] as num?)?.toDouble(),
      milestoneNote: body['milestoneNote'] as String?,
      recordedAtUtc: DateTime.tryParse(_s(body['recordedAtUtc'])) ?? DateTime.now().toUtc(),
      ageMonthsAtRecording: body['ageMonthsAtRecording'] as int? ?? 0,
      isOutOfRange: body['isOutOfRange'] as bool? ?? false,
      heightStatus: body['heightStatus']?.toString(),
      weightStatus: body['weightStatus']?.toString(),
    );
  }

  @override
  Future<List<GrowthEntryItem>> listGrowthEntries(String childProfileId) async {
    final list = await _jsonList(
      await _client.get(
        _uri('/api/v1/maternal/child-profiles/$childProfileId/growth-entries'),
        headers: _headers,
      ),
    );
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return GrowthEntryItem(
        id: _s(item['id']),
        childProfileId: childProfileId,
        heightCm: (item['heightCm'] as num?)?.toDouble(),
        weightKg: (item['weightKg'] as num?)?.toDouble(),
        milestoneNote: item['milestoneNote'] as String?,
        recordedAtUtc: DateTime.tryParse(_s(item['recordedAtUtc'])) ?? DateTime.now().toUtc(),
        ageMonthsAtRecording: item['ageMonthsAtRecording'] as int? ?? 0,
        isOutOfRange: item['isOutOfRange'] as bool? ?? false,
        heightStatus: item['heightStatus']?.toString(),
        weightStatus: item['weightStatus']?.toString(),
      );
    }).toList();
  }

  @override
  Future<List<VaccinationScheduleItem>> listVaccinationSchedule(String childProfileId) async {
    final list = await _jsonList(
      await _client.get(
        _uri('/api/v1/maternal/child-profiles/$childProfileId/vaccination-schedule'),
        headers: _headers,
      ),
    );
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return VaccinationScheduleItem(
        vaccineName: _s(item['vaccineName'] ?? item['name']),
        dueDate: DateTime.tryParse(_s(item['dueDate'] ?? item['recommendedDate'])) ??
            DateTime.now().toUtc(),
        status: _s(item['status']),
      );
    }).toList();
  }

  @override
  Future<SecondOpinionItem> requestSecondOpinion({
    required String consultingDoctorId,
    required List<String> sharedSections,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/second-opinions'),
        headers: _headers,
        body: jsonEncode({
          'consultingDoctorId': consultingDoctorId,
          'sharedSections': sharedSections,
        }),
      ),
    );
    final item = SecondOpinionItem(
      id: _s(body['id']),
      consultingDoctorId: _s(body['consultingDoctorId']),
      sharedSections: (body['sharedSections'] as List<dynamic>? ?? [])
          .map((s) => s.toString())
          .toList(),
      status: _s(body['status']),
      createdAtUtc: DateTime.tryParse(_s(body['createdAtUtc'])) ?? DateTime.now().toUtc(),
      clinicalNotes: body['clinicalNotes'] as String?,
      declineReason: body['declineReason'] as String?,
      accessGrantedAtUtc: body['accessGrantedAtUtc'] != null
          ? DateTime.tryParse(_s(body['accessGrantedAtUtc']))
          : null,
      accessRevokedAtUtc: body['accessRevokedAtUtc'] != null
          ? DateTime.tryParse(_s(body['accessRevokedAtUtc']))
          : null,
    );
    _localSecondOpinions.insert(0, item);
    return item;
  }

  @override
  Future<List<SecondOpinionItem>> listSecondOpinions() async =>
      List.unmodifiable(_localSecondOpinions);
}
