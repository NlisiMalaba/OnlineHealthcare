import 'dart:convert';

import 'package:http/http.dart' as http;

import '../core/api_exception.dart';
import '../core/app_config.dart';
import '../core/session/auth_session.dart';
import '../realtime/realtime_models.dart';
import 'models.dart';
import 'patient_repository.dart';

class HttpPatientRepository implements PatientRepository {
  HttpPatientRepository({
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

  Future<Map<String, dynamic>> _json(http.Response response) async {
    if (response.statusCode >= 400) {
      String message = 'Request failed (${response.statusCode})';
      String? code;
      try {
        final body = jsonDecode(response.body) as Map<String, dynamic>;
        final error = body['error'] as Map<String, dynamic>?;
        message = error?['message'] as String? ?? message;
        code = error?['code'] as String?;
      } catch (_) {}
      throw ApiException(message, statusCode: response.statusCode, code: code);
    }
    if (response.body.isEmpty) {
      return {};
    }
    final decoded = jsonDecode(response.body);
    if (decoded is Map<String, dynamic>) {
      return decoded;
    }
    return {'data': decoded};
  }

  @override
  Future<void> register({
    required String fullName,
    required String email,
    required String password,
    String? phoneNumber,
  }) async {
    final response = await _client.post(
      _uri('/api/v1/identity/patients/register'),
      headers: _headers,
      body: jsonEncode({
        'authProvider': 'Email',
        'fullName': fullName,
        'email': email,
        'password': password,
        if (phoneNumber != null) 'phoneNumber': phoneNumber,
      }),
    );
    await _json(response);
    await login(email: email, password: password);
  }

  @override
  Future<void> login({required String email, required String password}) async {
    final response = await _client.post(
      _uri('/api/v1/auth/login'),
      headers: _headers,
      body: jsonEncode({
        'email': email,
        'password': password,
        'deviceFingerprint': 'flutter-patient-app',
      }),
    );
    final body = await _json(response);
    final token = body['accessToken'] as String?;
    if (token == null || token.isEmpty) {
      throw ApiException('Login did not return an access token. MFA or device verification may be required.');
    }
    await _session.signIn(accessToken: token, displayName: email.split('@').first);
  }

  @override
  Future<PatientProfile> getProfile() async {
    final response = await _client.get(_uri('/api/v1/identity/patients/me/profile'), headers: _headers);
    final body = await _json(response);
    return PatientProfile(
      patientId: body['patientId'] as String,
      fullName: body['fullName'] as String,
      dateOfBirth: body['dateOfBirth'] != null ? DateTime.tryParse(body['dateOfBirth'] as String) : null,
      bloodType: body['bloodType'] as String?,
      knownAllergies: (body['knownAllergies'] as List<dynamic>? ?? []).cast<String>(),
      chronicConditions: (body['chronicConditions'] as List<dynamic>? ?? []).cast<String>(),
      profilePhotoUrl: body['profilePhotoUrl'] as String?,
    );
  }

  @override
  Future<PatientProfile> updateProfile({
    String? fullName,
    DateTime? dateOfBirth,
    String? bloodType,
    List<String>? knownAllergies,
    List<String>? chronicConditions,
  }) async {
    final request = http.MultipartRequest('PATCH', _uri('/api/v1/identity/patients/me/profile'));
    request.headers.addAll({
      'Accept': 'application/json',
      if (_session.accessToken != null) 'Authorization': 'Bearer ${_session.accessToken}',
    });
    if (fullName != null) request.fields['fullName'] = fullName;
    if (dateOfBirth != null) {
      request.fields['dateOfBirth'] = dateOfBirth.toIso8601String().split('T').first;
    }
    if (bloodType != null) request.fields['bloodType'] = bloodType;
    if (knownAllergies != null) request.fields['knownAllergies'] = knownAllergies.join(',');
    if (chronicConditions != null) request.fields['chronicConditions'] = chronicConditions.join(',');
    final streamed = await request.send();
    final response = await http.Response.fromStream(streamed);
    final body = await _json(response);
    return PatientProfile(
      patientId: body['patientId'] as String,
      fullName: body['fullName'] as String,
      dateOfBirth: body['dateOfBirth'] != null ? DateTime.tryParse(body['dateOfBirth'] as String) : null,
      bloodType: body['bloodType'] as String?,
      knownAllergies: (body['knownAllergies'] as List<dynamic>? ?? []).cast<String>(),
      chronicConditions: (body['chronicConditions'] as List<dynamic>? ?? []).cast<String>(),
      profilePhotoUrl: body['profilePhotoUrl'] as String?,
    );
  }

  @override
  Future<List<DoctorSearchResult>> searchDoctors({
    String? specialty,
    double? minRating,
    double? patientLatitude,
    double? patientLongitude,
  }) async {
    final query = <String, String>{
      if (specialty != null && specialty.isNotEmpty) 'specialty': specialty,
      if (minRating != null) 'minRating': minRating.toString(),
      if (patientLatitude != null) 'patientLatitude': patientLatitude.toString(),
      if (patientLongitude != null) 'patientLongitude': patientLongitude.toString(),
      'page': '1',
      'pageSize': '50',
    };
    final response = await _client.get(_uri('/api/v1/search/doctors', query), headers: _headers);
    final body = await _json(response);
    final results = body['results'] as List<dynamic>? ?? [];
    return results.map((raw) {
      final item = raw as Map<String, dynamic>;
      return DoctorSearchResult(
        doctorId: item['doctorId'] as String,
        name: item['name'] as String,
        specialty: item['specialty'] as String? ?? '',
        averageRating: (item['averageRating'] as num?)?.toDouble() ?? 0,
        totalReviews: item['totalReviews'] as int? ?? 0,
        virtualFee: (item['virtualFee'] as num?)?.toDouble() ?? 0,
        physicalFee: (item['physicalFee'] as num?)?.toDouble() ?? 0,
        distanceKilometers: (item['distanceKilometers'] as num?)?.toDouble(),
      );
    }).toList();
  }

  @override
  Future<List<AvailabilitySlot>> listDoctorSlots(String doctorId) async {
    final response = await _client.get(
      _uri('/api/v1/appointments/doctors/$doctorId/availability-slots'),
      headers: _headers,
    );
    final decoded = jsonDecode(response.body);
    if (response.statusCode >= 400) {
      throw ApiException('Failed to load availability slots', statusCode: response.statusCode);
    }
    final list = decoded as List<dynamic>;
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return AvailabilitySlot(
        id: item['id'] as String,
        dayOfWeek: item['dayOfWeek'].toString(),
        startTime: item['startTime'].toString(),
        endTime: item['endTime'].toString(),
        slotDurationMinutes: item['slotDurationMinutes'] as int? ?? 30,
        appointmentType: item['appointmentType'].toString(),
      );
    }).toList();
  }

  @override
  Future<PatientAppointment> bookAppointment({
    required String doctorId,
    required String slotId,
    required DateTime scheduledAtUtc,
    required String consultationType,
  }) async {
    final response = await _client.post(
      _uri('/api/v1/appointments/bookings'),
      headers: _headers,
      body: jsonEncode({
        'doctorId': doctorId,
        'slotId': slotId,
        'scheduledAtUtc': scheduledAtUtc.toUtc().toIso8601String(),
        'consultationType': consultationType,
      }),
    );
    final body = await _json(response);
    return PatientAppointment(
      appointmentId: body['appointmentId'] as String,
      doctorId: body['doctorId'] as String,
      doctorName: 'Doctor',
      slotId: body['slotId'] as String,
      scheduledAtUtc: DateTime.parse(body['scheduledAtUtc'] as String),
      status: body['status'].toString(),
      consultationType: body['consultationType'].toString(),
    );
  }

  @override
  Future<List<PatientAppointment>> listAppointments() async {
    final response = await _client.get(_uri('/api/v1/appointments/bookings'), headers: _headers);
    final decoded = jsonDecode(response.body);
    if (response.statusCode >= 400) {
      throw ApiException('Failed to load appointments', statusCode: response.statusCode);
    }
    final list = decoded as List<dynamic>;
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return PatientAppointment(
        appointmentId: item['appointmentId'] as String,
        doctorId: item['doctorId'] as String,
        doctorName: 'Doctor',
        slotId: item['slotId'] as String,
        scheduledAtUtc: DateTime.parse(item['scheduledAtUtc'] as String),
        status: item['status'].toString(),
        consultationType: item['consultationType'].toString(),
      );
    }).toList();
  }

  @override
  Future<void> cancelAppointment(String appointmentId, {String? reason}) async {
    final response = await _client.post(
      _uri('/api/v1/appointments/bookings/$appointmentId/cancel'),
      headers: _headers,
      body: jsonEncode({'reason': reason}),
    );
    await _json(response);
  }

  @override
  Future<TelemedicineJoinResult> joinTelemedicine(String appointmentId, {String mode = 'Video'}) async {
    final response = await _client.post(
      _uri('/api/v1/appointments/$appointmentId/join'),
      headers: _headers,
      body: jsonEncode({'mode': mode}),
    );
    final body = await _json(response);
    return TelemedicineJoinResult(
      sessionId: body['sessionId'] as String,
      appointmentId: body['appointmentId'] as String,
      channelName: body['channelName'] as String,
      rtcToken: body['rtcToken'] as String,
      mode: body['mode'].toString(),
    );
  }

  @override
  Future<PatientQueueEntry> joinClinicQueue(String appointmentId) async {
    final body = await _json(
      await _client.post(
        _uri('/api/v1/queue/join'),
        headers: _headers,
        body: jsonEncode({'appointmentId': appointmentId}),
      ),
    );
    return PatientQueueEntry(
      id: body['id']?.toString() ?? '',
      appointmentId: body['appointmentId']?.toString() ?? appointmentId,
      patientId: body['patientId']?.toString() ?? '',
      doctorId: body['doctorId']?.toString() ?? '',
      patientName: body['patientName']?.toString() ?? '',
      appointmentScheduledAtUtc:
          DateTime.tryParse(body['appointmentScheduledAtUtc']?.toString() ?? '') ?? DateTime.now().toUtc(),
      queuePosition: body['queuePosition'] as int? ?? 0,
      estimatedWaitMinutes: body['estimatedWaitMinutes'] as int? ?? 0,
      arrivalStatus: body['arrivalStatus']?.toString() ?? '',
      joinedAtUtc: DateTime.tryParse(body['joinedAtUtc']?.toString() ?? '') ?? DateTime.now().toUtc(),
    );
  }

  @override
  Future<List<PrescriptionItem>> listPrescriptions() async {
    final response = await _client.get(_uri('/api/v1/prescriptions/me'), headers: _headers);
    final decoded = jsonDecode(response.body);
    if (response.statusCode >= 400) {
      throw ApiException('Failed to load prescriptions', statusCode: response.statusCode);
    }
    final list = decoded as List<dynamic>;
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return PrescriptionItem(
        id: item['id'] as String,
        medicationName: item['medicationName'] as String,
        dosage: item['dosage'] as String,
        frequency: item['frequency'] as String,
        durationDays: item['durationDays'] as int? ?? 0,
        status: item['status'].toString(),
        issuedAtUtc: DateTime.parse(item['issuedAtUtc'] as String),
        expiresAtUtc: DateTime.parse(item['expiresAtUtc'] as String),
        specialInstructions: item['specialInstructions'] as String?,
      );
    }).toList();
  }

  @override
  Future<List<PharmacySearchResult>> searchPharmacies({String? medicationSku}) async {
    final query = <String, String>{
      if (medicationSku != null) 'medicationSku': medicationSku,
      'hasStock': 'true',
      'page': '1',
      'pageSize': '20',
    };
    final response = await _client.get(_uri('/api/v1/search/pharmacies', query), headers: _headers);
    final body = await _json(response);
    final results = body['results'] as List<dynamic>? ?? [];
    return results.map((raw) {
      final item = raw as Map<String, dynamic>;
      return PharmacySearchResult(
        pharmacyId: item['pharmacyId'] as String,
        name: item['name'] as String,
        address: item['address'] as String? ?? '',
        hasStock: item['hasStock'] as bool? ?? false,
        distanceKilometers: (item['distanceKilometers'] as num?)?.toDouble(),
      );
    }).toList();
  }

  @override
  Future<MedicationOrder> placeMedicationOrder({
    required String prescriptionId,
    required String pharmacyId,
    required String medicationSku,
  }) async {
    final response = await _client.post(
      _uri('/api/v1/pharmacy/orders'),
      headers: {
        ..._headers,
        'Idempotency-Key': 'flutter-${DateTime.now().millisecondsSinceEpoch}',
      },
      body: jsonEncode({
        'prescriptionId': prescriptionId,
        'pharmacyId': pharmacyId,
        'medicationSku': medicationSku,
        'deliveryType': 'Pickup',
      }),
    );
    final body = await _json(response);
    return MedicationOrder(
      id: body['id'] as String,
      prescriptionId: body['prescriptionId'] as String,
      pharmacyName: pharmacyId,
      medicationName: body['medicationName'] as String? ?? medicationSku,
      status: body['status'].toString(),
      createdAtUtc: DateTime.parse(body['createdAtUtc'] as String),
    );
  }

  @override
  Future<AdherenceSummary> getAdherenceSummary({String period = 'Weekly'}) async {
    final response = await _client.get(
      _uri('/api/v1/wellness/adherence/summary', {'period': period}),
      headers: _headers,
    );
    final body = await _json(response);
    final schedules = (body['schedules'] as List<dynamic>? ?? []).map((raw) {
      final item = raw as Map<String, dynamic>;
      return AdherenceSchedule(
        scheduleId: item['scheduleId'] as String,
        medicationName: item['medicationName'] as String,
        status: item['status'].toString(),
        adherenceRate: (item['adherenceRate'] as num?)?.toDouble() ?? 0,
      );
    }).toList();
    return AdherenceSummary(
      period: body['period'].toString(),
      totalDoses: body['totalDoses'] as int? ?? 0,
      takenDoses: body['takenDoses'] as int? ?? 0,
      missedDoses: body['missedDoses'] as int? ?? 0,
      adherenceRate: (body['adherenceRate'] as num?)?.toDouble() ?? 0,
      schedules: schedules,
    );
  }

  @override
  Future<void> confirmDose({required String scheduleId, required DateTime scheduledAtUtc}) async {
    final response = await _client.post(
      _uri('/api/v1/wellness/schedules/$scheduleId/doses/confirm'),
      headers: _headers,
      body: jsonEncode({'scheduledAtUtc': scheduledAtUtc.toUtc().toIso8601String()}),
    );
    await _json(response);
  }

  @override
  Future<HealthRecordView> getHealthRecord() async {
    final response = await _client.get(_uri('/api/v1/patients/me/health-record'), headers: _headers);
    final body = await _json(response);
    final entries = (body['entries'] as List<dynamic>? ?? []).map((raw) {
      final item = raw as Map<String, dynamic>;
      return HealthRecordEntry(
        id: item['id'] as String,
        entryType: item['entryType'].toString(),
        summary: item['content']?.toString() ?? item['entryType'].toString(),
        createdAtUtc: DateTime.parse(item['createdAtUtc'] as String),
      );
    }).toList();
    return HealthRecordView(
      healthRecordId: body['healthRecordId'] as String,
      patientId: body['patientId'] as String,
      createdAtUtc: DateTime.parse(body['createdAtUtc'] as String),
      entries: entries,
    );
  }

  @override
  Future<List<NextOfKinContact>> listNextOfKin() async {
    final response = await _client.get(_uri('/api/v1/next-of-kin'), headers: _headers);
    final decoded = jsonDecode(response.body);
    if (response.statusCode >= 400) {
      throw ApiException('Failed to load next of kin', statusCode: response.statusCode);
    }
    final list = decoded as List<dynamic>;
    return list.map((raw) {
      final item = raw as Map<String, dynamic>;
      return NextOfKinContact(
        id: item['id'] as String,
        fullName: item['fullName'] as String,
        relationship: item['relationship'] as String,
        phoneNumber: item['phoneNumber'] as String,
        email: item['email'] as String?,
        isMentalHealthContact: item['isMentalHealthContact'] as bool? ?? false,
      );
    }).toList();
  }

  @override
  Future<NextOfKinContact> addNextOfKin({
    required String fullName,
    required String relationship,
    required String phoneNumber,
    String? email,
    bool isMentalHealthContact = false,
  }) async {
    final response = await _client.post(
      _uri('/api/v1/next-of-kin'),
      headers: _headers,
      body: jsonEncode({
        'fullName': fullName,
        'relationship': relationship,
        'phoneNumber': phoneNumber,
        'email': email,
        'isMentalHealthContact': isMentalHealthContact,
      }),
    );
    final body = await _json(response);
    return NextOfKinContact(
      id: body['id'] as String,
      fullName: body['fullName'] as String,
      relationship: body['relationship'] as String,
      phoneNumber: body['phoneNumber'] as String,
      email: body['email'] as String?,
      isMentalHealthContact: body['isMentalHealthContact'] as bool? ?? false,
    );
  }

  @override
  Future<void> deleteNextOfKin(String contactId) async {
    final response = await _client.delete(_uri('/api/v1/next-of-kin/$contactId'), headers: _headers);
    if (response.statusCode >= 400) {
      throw ApiException('Failed to delete contact', statusCode: response.statusCode);
    }
  }
}
