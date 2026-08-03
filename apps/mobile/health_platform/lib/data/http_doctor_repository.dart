import 'dart:convert';

import 'package:http/http.dart' as http;

import '../core/api_exception.dart';
import '../core/app_config.dart';
import '../core/session/auth_session.dart';
import 'doctor_models.dart';
import 'doctor_repository.dart';

class HttpDoctorRepository implements DoctorRepository {
  HttpDoctorRepository({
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
    final decoded = jsonDecode(response.body);
    return decoded as Map<String, dynamic>;
  }

  Future<List<dynamic>> _jsonList(http.Response response) async {
    if (response.statusCode >= 400) {
      throw _toApiException(response);
    }
    final decoded = jsonDecode(response.body);
    return decoded as List<dynamic>;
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

  @override
  Future<LoginOutcome> login({
    required String email,
    required String password,
  }) async {
    final response = await _client.post(
      _uri('/api/v1/auth/login'),
      headers: _headers,
      body: jsonEncode({
        'email': email,
        'password': password,
        'deviceFingerprint': 'flutter-doctor-app',
      }),
    );
    final body = await _jsonMap(response);
    final result = _asString(body['result']);
    final displayName = email.split('@').first;

    if (result == 'TwoFactorRequired') {
      final challenge = body['mfaChallengeToken'] as String?;
      if (challenge == null || challenge.isEmpty) {
        throw ApiException('MFA challenge token missing from login response.');
      }
      return LoginOutcome.mfaRequired(
        mfaChallengeToken: challenge,
        displayName: displayName,
      );
    }

    final token = body['accessToken'] as String?;
    if (token == null || token.isEmpty) {
      throw ApiException('Login did not return an access token.');
    }

    await _session.signIn(
      accessToken: token,
      displayName: displayName,
      role: AppRole.doctor,
    );
    return LoginOutcome.authenticated(accessToken: token, displayName: displayName);
  }

  @override
  Future<LoginOutcome> completeMfa({
    required String mfaChallengeToken,
    required String twoFactorCode,
    String twoFactorProvider = 'Authenticator',
  }) async {
    final response = await _client.post(
      _uri('/api/v1/auth/login/mfa'),
      headers: _headers,
      body: jsonEncode({
        'mfaChallengeToken': mfaChallengeToken,
        'twoFactorCode': twoFactorCode,
        'twoFactorProvider': twoFactorProvider,
        'deviceFingerprint': 'flutter-doctor-app',
      }),
    );
    final body = await _jsonMap(response);
    final token = body['accessToken'] as String?;
    if (token == null || token.isEmpty) {
      throw ApiException('MFA completion did not return an access token.');
    }
    final displayName = _session.displayName ?? 'Doctor';
    await _session.signIn(
      accessToken: token,
      displayName: displayName,
      role: AppRole.doctor,
    );
    return LoginOutcome.authenticated(accessToken: token, displayName: displayName);
  }

  @override
  Future<DoctorDashboard> getDashboard() async {
    final response = await _client.get(_uri('/api/v1/doctor/dashboard'), headers: _headers);
    final body = await _jsonMap(response);
    return DoctorDashboard(
      upcomingAppointments: (body['upcomingAppointments'] as List<dynamic>? ?? [])
          .map((raw) {
            final item = raw as Map<String, dynamic>;
            return DoctorAppointment(
              appointmentId: _asString(item['appointmentId']),
              patientId: _asString(item['patientId']),
              patientName: _asString(item['patientName']),
              scheduledAtUtc: DateTime.parse(item['scheduledAtUtc'] as String),
              consultationType: _asString(item['consultationType']),
              status: _asString(item['status']),
            );
          })
          .toList(),
      recentConsultations: (body['recentConsultations'] as List<dynamic>? ?? [])
          .map((raw) {
            final item = raw as Map<String, dynamic>;
            return DoctorRecentConsultation(
              appointmentId: _asString(item['appointmentId']),
              patientId: _asString(item['patientId']),
              patientName: _asString(item['patientName']),
              completedAtUtc: DateTime.parse(item['completedAtUtc'] as String),
              consultationType: _asString(item['consultationType']),
            );
          })
          .toList(),
      pendingPrescriptions: (body['pendingPrescriptions'] as List<dynamic>? ?? [])
          .map((raw) {
            final item = raw as Map<String, dynamic>;
            return DoctorPendingPrescription(
              prescriptionId: _asString(item['prescriptionId']),
              patientId: _asString(item['patientId']),
              patientName: _asString(item['patientName']),
              medicationName: _asString(item['medicationName']),
              dosage: _asString(item['dosage']),
              frequency: _asString(item['frequency']),
              issuedAtUtc: DateTime.parse(item['issuedAtUtc'] as String),
              expiresAtUtc: DateTime.parse(item['expiresAtUtc'] as String),
            );
          })
          .toList(),
      patients: (body['patients'] as List<dynamic>? ?? []).map((raw) {
        final item = raw as Map<String, dynamic>;
        final active = (item['activePrescriptions'] as List<dynamic>? ?? [])
            .map((rx) => _asString((rx as Map<String, dynamic>)['medicationName']))
            .toList();
        return DoctorPatientSummary(
          patientId: _asString(item['patientId']),
          patientName: _asString(item['patientName']),
          lastConsultationAtUtc: item['lastConsultationAtUtc'] != null
              ? DateTime.tryParse(item['lastConsultationAtUtc'] as String)
              : null,
          activePrescriptions: active,
        );
      }).toList(),
    );
  }

  @override
  Future<List<DoctorAvailabilitySlot>> listMyAvailabilitySlots() async {
    final list = await _jsonList(
      await _client.get(_uri('/api/v1/appointments/doctors/me/availability-slots'), headers: _headers),
    );
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return DoctorAvailabilitySlot(
        id: _asString(item['id']),
        dayOfWeek: _asString(item['dayOfWeek']),
        startTime: _asString(item['startTime']),
        endTime: _asString(item['endTime']),
        slotDurationMinutes: item['slotDurationMinutes'] as int? ?? 30,
        appointmentType: _asString(item['appointmentType']),
      );
    }).toList();
  }

  @override
  Future<DoctorAppointment> rescheduleAppointment({
    required String appointmentId,
    required String newSlotId,
    required DateTime newScheduledAtUtc,
  }) async {
    final response = await _client.post(
      _uri('/api/v1/appointments/doctors/me/bookings/$appointmentId/reschedule'),
      headers: _headers,
      body: jsonEncode({
        'newSlotId': newSlotId,
        'newScheduledAtUtc': newScheduledAtUtc.toUtc().toIso8601String(),
      }),
    );
    final body = await _jsonMap(response);
    return DoctorAppointment(
      appointmentId: _asString(body['appointmentId']),
      patientId: '',
      patientName: '',
      scheduledAtUtc: DateTime.parse(body['scheduledAtUtc'] as String),
      consultationType: _asString(body['appointmentType']),
      status: _asString(body['status']),
    );
  }

  @override
  Future<DoctorTelemedicineSession> joinTelemedicine(
    String appointmentId, {
    String mode = 'Video',
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/appointments/$appointmentId/join'),
        headers: _headers,
        body: jsonEncode({'mode': mode}),
      ),
    );
    return DoctorTelemedicineSession(
      sessionId: _asString(body['sessionId']),
      appointmentId: _asString(body['appointmentId']),
      channelName: _asString(body['channelName']),
      rtcToken: _asString(body['rtcToken']),
      mode: _asString(body['mode']),
      recordingConsent: body['recordingConsent'] as bool? ?? false,
      recordingEnabled: body['recordingEnabled'] as bool? ?? false,
    );
  }

  @override
  Future<DoctorTelemedicineSession> enableRecording(String appointmentId) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/appointments/$appointmentId/recording/enable'),
        headers: _headers,
        body: '{}',
      ),
    );
    return DoctorTelemedicineSession(
      sessionId: _asString(body['sessionId']),
      appointmentId: _asString(body['appointmentId']),
      channelName: '',
      rtcToken: '',
      mode: 'Video',
      recordingConsent: body['recordingConsent'] as bool? ?? false,
      recordingEnabled: body['recordingEnabled'] as bool? ?? false,
    );
  }

  @override
  Future<void> endTelemedicine(String appointmentId) async {
    await _jsonMap(
      await _client.post(
        _uri('/api/v1/appointments/$appointmentId/telemedicine/end'),
        headers: _headers,
        body: '{}',
      ),
    );
  }

  @override
  Future<IssuedPrescription> issuePrescription({
    required String patientId,
    required String medicationName,
    required String dosage,
    required String frequency,
    required int durationDays,
    String? specialInstructions,
    String? appointmentId,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/prescriptions'),
        headers: _headers,
        body: jsonEncode({
          'patientId': patientId,
          'medicationName': medicationName,
          'dosage': dosage,
          'frequency': frequency,
          'durationDays': durationDays,
          'specialInstructions': specialInstructions,
          'appointmentId': appointmentId,
        }),
      ),
    );
    return IssuedPrescription(
      id: _asString(body['id']),
      patientId: _asString(body['patientId']),
      medicationName: _asString(body['medicationName']),
      dosage: _asString(body['dosage']),
      frequency: _asString(body['frequency']),
      durationDays: body['durationDays'] as int? ?? durationDays,
      status: _asString(body['status']),
      issuedAtUtc: DateTime.parse(body['issuedAtUtc'] as String),
      expiresAtUtc: DateTime.parse(body['expiresAtUtc'] as String),
    );
  }

  @override
  Future<DoctorHealthRecordView> getPatientHealthRecord(String patientId) async {
    final body = await _jsonMap(
      await _client.get(
        _uri('/api/v1/doctors/me/patients/$patientId/health-record'),
        headers: _headers,
      ),
    );
    final entries = (body['entries'] as List<dynamic>? ?? []).map((raw) {
      final item = raw as Map<String, dynamic>;
      return DoctorHealthRecordEntry(
        id: _asString(item['id']),
        entryType: _asString(item['entryType']),
        summary: item['content']?.toString() ?? _asString(item['entryType']),
        createdAtUtc: DateTime.parse(item['createdAtUtc'] as String),
        isVisibleToPatient: item['isVisibleToPatient'] as bool? ?? false,
      );
    }).toList();
    return DoctorHealthRecordView(
      healthRecordId: _asString(body['healthRecordId']),
      patientId: _asString(body['patientId']),
      createdAtUtc: DateTime.parse(body['createdAtUtc'] as String),
      entries: entries,
    );
  }

  @override
  Future<DoctorHealthRecordEntry> addConsultationNote({
    required String healthRecordId,
    required String notes,
    String? appointmentId,
    bool isVisibleToPatient = true,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/health-records/$healthRecordId/entries'),
        headers: _headers,
        body: jsonEncode({
          'entryType': 'consultation_note',
          'isVisibleToPatient': isVisibleToPatient,
          'consultationNote': {
            'notes': notes,
            'appointmentId': appointmentId,
          },
        }),
      ),
    );
    return DoctorHealthRecordEntry(
      id: _asString(body['id']),
      entryType: _asString(body['entryType']),
      summary: notes,
      createdAtUtc: DateTime.parse(body['createdAtUtc'] as String),
      isVisibleToPatient: body['isVisibleToPatient'] as bool? ?? isVisibleToPatient,
    );
  }

  @override
  Future<CreatedReferral> createReferral({
    required String patientId,
    String? receivingDoctorId,
    String? receivingHospitalName,
    required String reason,
    String? clinicalNotes,
    required List<String> sharedHealthRecordSections,
    required DateTime patientConsentAtUtc,
  }) async {
    final body = await _jsonMap(
      await _client.post(
        _uri('/api/v1/referrals'),
        headers: _headers,
        body: jsonEncode({
          'patientId': patientId,
          'receivingDoctorId': receivingDoctorId,
          'receivingHospitalName': receivingHospitalName,
          'reason': reason,
          'clinicalNotes': clinicalNotes,
          'sharedHealthRecordSections': sharedHealthRecordSections,
          'patientConsentAtUtc': patientConsentAtUtc.toUtc().toIso8601String(),
        }),
      ),
    );
    return CreatedReferral(
      id: _asString(body['id']),
      patientId: _asString(body['patientId']),
      reason: _asString(body['reason']),
      status: _asString(body['status']),
      receivingDoctorId: body['receivingDoctorId']?.toString(),
      receivingHospitalName: body['receivingHospitalName'] as String?,
    );
  }

  @override
  Future<List<DoctorQueueEntry>> listQueue() async {
    final list = await _jsonList(await _client.get(_uri('/api/v1/queue/me'), headers: _headers));
    return list.map(_mapQueueEntry).toList();
  }

  @override
  Future<List<DoctorQueueEntry>> advanceQueue() async {
    final list = await _jsonList(await _client.post(_uri('/api/v1/queue/advance'), headers: _headers, body: '{}'));
    return list.map(_mapQueueEntry).toList();
  }

  @override
  Future<DoctorQueueEntry> markQueueEntrySeen(String queueEntryId) async {
    final body = await _jsonMap(
      await _client.post(_uri('/api/v1/queue/entries/$queueEntryId/seen'), headers: _headers, body: '{}'),
    );
    return _mapQueueEntry(body);
  }

  @override
  Future<void> markQueueEntryAbsent(String queueEntryId) async {
    final response = await _client.post(
      _uri('/api/v1/queue/entries/$queueEntryId/absent'),
      headers: _headers,
      body: '{}',
    );
    if (response.statusCode >= 400) {
      throw _toApiException(response);
    }
  }

  @override
  Future<List<DoctorQueueEntry>> recalculateQueueDelay(int delayMinutes) async {
    final list = await _jsonList(
      await _client.post(
        _uri('/api/v1/queue/recalculate-delay'),
        headers: _headers,
        body: jsonEncode({'delayMinutes': delayMinutes}),
      ),
    );
    return list.map(_mapQueueEntry).toList();
  }

  DoctorQueueEntry _mapQueueEntry(dynamic raw) {
    final item = raw as Map<String, dynamic>;
    return DoctorQueueEntry(
      id: _asString(item['id']),
      appointmentId: _asString(item['appointmentId']),
      patientId: _asString(item['patientId']),
      patientName: _asString(item['patientName']),
      appointmentScheduledAtUtc: DateTime.parse(item['appointmentScheduledAtUtc'] as String),
      queuePosition: item['queuePosition'] as int? ?? 0,
      estimatedWaitMinutes: item['estimatedWaitMinutes'] as int? ?? 0,
      arrivalStatus: _asString(item['arrivalStatus']),
    );
  }
}
