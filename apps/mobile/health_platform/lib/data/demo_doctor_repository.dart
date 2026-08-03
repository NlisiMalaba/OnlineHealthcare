import '../core/api_exception.dart';
import '../core/session/auth_session.dart';
import 'doctor_models.dart';
import 'doctor_repository.dart';

class DemoDoctorRepository implements DoctorRepository {
  DemoDoctorRepository({required AuthSession session}) : _session = session;

  final AuthSession _session;

  final _slots = <DoctorAvailabilitySlot>[
    const DoctorAvailabilitySlot(
      id: 'doc-slot-1',
      dayOfWeek: 'Monday',
      startTime: '09:00',
      endTime: '12:00',
      slotDurationMinutes: 30,
      appointmentType: 'Virtual',
    ),
    const DoctorAvailabilitySlot(
      id: 'doc-slot-2',
      dayOfWeek: 'Tuesday',
      startTime: '14:00',
      endTime: '17:00',
      slotDurationMinutes: 30,
      appointmentType: 'Physical',
    ),
  ];

  late final List<DoctorAppointment> _upcoming = [
    DoctorAppointment(
      appointmentId: 'd-appt-1',
      patientId: 'pat-1',
      patientName: 'Tendai Moyo',
      scheduledAtUtc: DateTime.now().toUtc().add(const Duration(hours: 2)),
      consultationType: 'Virtual',
      status: 'Confirmed',
    ),
    DoctorAppointment(
      appointmentId: 'd-appt-2',
      patientId: 'pat-2',
      patientName: 'Rudo Ncube',
      scheduledAtUtc: DateTime.now().toUtc().add(const Duration(hours: 4)),
      consultationType: 'Physical',
      status: 'Confirmed',
    ),
  ];

  final _queue = <DoctorQueueEntry>[
    DoctorQueueEntry(
      id: 'q-1',
      appointmentId: 'd-appt-2',
      patientId: 'pat-2',
      patientName: 'Rudo Ncube',
      appointmentScheduledAtUtc: DateTime.now().toUtc().add(const Duration(hours: 4)),
      queuePosition: 1,
      estimatedWaitMinutes: 0,
      arrivalStatus: 'arrived',
    ),
    DoctorQueueEntry(
      id: 'q-2',
      appointmentId: 'd-appt-3',
      patientId: 'pat-3',
      patientName: 'Tariro Dube',
      appointmentScheduledAtUtc: DateTime.now().toUtc().add(const Duration(hours: 5)),
      queuePosition: 2,
      estimatedWaitMinutes: 25,
      arrivalStatus: 'arrived',
    ),
  ];

  final _healthRecords = <String, DoctorHealthRecordView>{
    'pat-1': DoctorHealthRecordView(
      healthRecordId: 'hr-pat-1',
      patientId: 'pat-1',
      createdAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 200)),
      entries: [
        DoctorHealthRecordEntry(
          id: 'hre-1',
          entryType: 'ConsultationNote',
          summary: 'Hypertension follow-up; BP improving on amlodipine.',
          createdAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 14)),
          isVisibleToPatient: true,
        ),
      ],
    ),
  };

  final _deniedPatients = <String>{'pat-denied'};

  @override
  Future<LoginOutcome> login({
    required String email,
    required String password,
  }) async {
    // Demo: emails containing "mfa" require a second factor.
    if (email.toLowerCase().contains('mfa')) {
      return LoginOutcome.mfaRequired(
        mfaChallengeToken: 'demo-mfa-challenge',
        displayName: 'Dr. Demo',
      );
    }

    await _session.signIn(
      accessToken: 'demo-doctor-token',
      displayName: 'Dr. Chipo Ncube',
      role: AppRole.doctor,
    );
    return LoginOutcome.authenticated(
      accessToken: 'demo-doctor-token',
      displayName: 'Dr. Chipo Ncube',
    );
  }

  @override
  Future<LoginOutcome> completeMfa({
    required String mfaChallengeToken,
    required String twoFactorCode,
    String twoFactorProvider = 'Authenticator',
  }) async {
    if (twoFactorCode.trim().length < 4) {
      throw StateError('Invalid MFA code.');
    }
    await _session.signIn(
      accessToken: 'demo-doctor-token',
      displayName: 'Dr. Chipo Ncube',
      role: AppRole.doctor,
    );
    return LoginOutcome.authenticated(
      accessToken: 'demo-doctor-token',
      displayName: 'Dr. Chipo Ncube',
    );
  }

  @override
  Future<DoctorDashboard> getDashboard() async {
    return DoctorDashboard(
      upcomingAppointments: List.unmodifiable(_upcoming),
      recentConsultations: [
        DoctorRecentConsultation(
          appointmentId: 'd-appt-0',
          patientId: 'pat-1',
          patientName: 'Tendai Moyo',
          completedAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 1)),
          consultationType: 'Virtual',
        ),
      ],
      pendingPrescriptions: [
        DoctorPendingPrescription(
          prescriptionId: 'rx-pending-1',
          patientId: 'pat-2',
          patientName: 'Rudo Ncube',
          medicationName: 'Metformin',
          dosage: '500mg',
          frequency: 'Twice daily',
          issuedAtUtc: DateTime.now().toUtc().subtract(const Duration(hours: 5)),
          expiresAtUtc: DateTime.now().toUtc().add(const Duration(days: 25)),
        ),
      ],
      patients: [
        DoctorPatientSummary(
          patientId: 'pat-1',
          patientName: 'Tendai Moyo',
          lastConsultationAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 1)),
          activePrescriptions: const ['Amlodipine'],
        ),
        const DoctorPatientSummary(
          patientId: 'pat-2',
          patientName: 'Rudo Ncube',
          activePrescriptions: ['Metformin'],
        ),
        const DoctorPatientSummary(
          patientId: 'pat-denied',
          patientName: 'Access Denied Demo',
          activePrescriptions: [],
        ),
      ],
    );
  }

  @override
  Future<List<DoctorAvailabilitySlot>> listMyAvailabilitySlots() async =>
      List.unmodifiable(_slots);

  @override
  Future<DoctorAppointment> rescheduleAppointment({
    required String appointmentId,
    required String newSlotId,
    required DateTime newScheduledAtUtc,
  }) async {
    final index = _upcoming.indexWhere((a) => a.appointmentId == appointmentId);
    if (index < 0) {
      throw StateError('Appointment not found.');
    }
    final current = _upcoming[index];
    final updated = DoctorAppointment(
      appointmentId: current.appointmentId,
      patientId: current.patientId,
      patientName: current.patientName,
      scheduledAtUtc: newScheduledAtUtc,
      consultationType: current.consultationType,
      status: 'Confirmed',
    );
    _upcoming[index] = updated;
    return updated;
  }

  @override
  Future<DoctorTelemedicineSession> joinTelemedicine(
    String appointmentId, {
    String mode = 'Video',
  }) async {
    return DoctorTelemedicineSession(
      sessionId: 'doc-session-$appointmentId',
      appointmentId: appointmentId,
      channelName: 'doctor-channel',
      rtcToken: 'demo-doctor-rtc-token',
      mode: mode,
      recordingConsent: true,
      recordingEnabled: false,
    );
  }

  @override
  Future<DoctorTelemedicineSession> enableRecording(String appointmentId) async {
    return DoctorTelemedicineSession(
      sessionId: 'doc-session-$appointmentId',
      appointmentId: appointmentId,
      channelName: 'doctor-channel',
      rtcToken: 'demo-doctor-rtc-token',
      mode: 'Video',
      recordingConsent: true,
      recordingEnabled: true,
    );
  }

  @override
  Future<void> endTelemedicine(String appointmentId) async {}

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
    final now = DateTime.now().toUtc();
    return IssuedPrescription(
      id: 'rx-${now.millisecondsSinceEpoch}',
      patientId: patientId,
      medicationName: medicationName,
      dosage: dosage,
      frequency: frequency,
      durationDays: durationDays,
      status: 'active',
      issuedAtUtc: now,
      expiresAtUtc: now.add(Duration(days: durationDays > 0 ? durationDays : 30)),
    );
  }

  @override
  Future<DoctorHealthRecordView> getPatientHealthRecord(String patientId) async {
    if (_deniedPatients.contains(patientId)) {
      throw ApiException(
        'Doctor does not have access to this health record.',
        statusCode: 403,
        code: 'ACCESS_DENIED',
      );
    }
    final record = _healthRecords[patientId];
    if (record == null) {
      throw ApiException(
        'Health record was not found.',
        statusCode: 404,
        code: 'HEALTH_RECORD_NOT_FOUND',
      );
    }
    return record;
  }

  @override
  Future<DoctorHealthRecordEntry> addConsultationNote({
    required String healthRecordId,
    required String notes,
    String? appointmentId,
    bool isVisibleToPatient = true,
  }) async {
    final entry = DoctorHealthRecordEntry(
      id: 'hre-${DateTime.now().millisecondsSinceEpoch}',
      entryType: 'ConsultationNote',
      summary: notes,
      createdAtUtc: DateTime.now().toUtc(),
      isVisibleToPatient: isVisibleToPatient,
    );
    final match = _healthRecords.entries.firstWhere(
      (e) => e.value.healthRecordId == healthRecordId,
      orElse: () => MapEntry(
        'unknown',
        DoctorHealthRecordView(
          healthRecordId: healthRecordId,
          patientId: 'unknown',
          createdAtUtc: DateTime.now().toUtc(),
          entries: const [],
        ),
      ),
    );
    if (match.key != 'unknown') {
      _healthRecords[match.key] = DoctorHealthRecordView(
        healthRecordId: match.value.healthRecordId,
        patientId: match.value.patientId,
        createdAtUtc: match.value.createdAtUtc,
        entries: [...match.value.entries, entry],
      );
    }
    return entry;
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
    return CreatedReferral(
      id: 'ref-${DateTime.now().millisecondsSinceEpoch}',
      patientId: patientId,
      reason: reason,
      status: 'pending',
      receivingDoctorId: receivingDoctorId,
      receivingHospitalName: receivingHospitalName,
    );
  }

  @override
  Future<List<DoctorQueueEntry>> listQueue() async => List.unmodifiable(_queue);

  @override
  Future<List<DoctorQueueEntry>> advanceQueue() async {
    if (_queue.isEmpty) return const [];
    final first = _queue.first;
    _queue[0] = DoctorQueueEntry(
      id: first.id,
      appointmentId: first.appointmentId,
      patientId: first.patientId,
      patientName: first.patientName,
      appointmentScheduledAtUtc: first.appointmentScheduledAtUtc,
      queuePosition: first.queuePosition,
      estimatedWaitMinutes: first.estimatedWaitMinutes,
      arrivalStatus: 'called',
    );
    return List.unmodifiable(_queue);
  }

  @override
  Future<DoctorQueueEntry> markQueueEntrySeen(String queueEntryId) async {
    final index = _queue.indexWhere((e) => e.id == queueEntryId);
    if (index < 0) throw StateError('Queue entry not found.');
    final current = _queue.removeAt(index);
    _reindexQueue();
    return DoctorQueueEntry(
      id: current.id,
      appointmentId: current.appointmentId,
      patientId: current.patientId,
      patientName: current.patientName,
      appointmentScheduledAtUtc: current.appointmentScheduledAtUtc,
      queuePosition: current.queuePosition,
      estimatedWaitMinutes: current.estimatedWaitMinutes,
      arrivalStatus: 'seen',
    );
  }

  @override
  Future<void> markQueueEntryAbsent(String queueEntryId) async {
    _queue.removeWhere((e) => e.id == queueEntryId);
    _reindexQueue();
  }

  @override
  Future<List<DoctorQueueEntry>> recalculateQueueDelay(int delayMinutes) async {
    for (var i = 0; i < _queue.length; i++) {
      final entry = _queue[i];
      _queue[i] = DoctorQueueEntry(
        id: entry.id,
        appointmentId: entry.appointmentId,
        patientId: entry.patientId,
        patientName: entry.patientName,
        appointmentScheduledAtUtc: entry.appointmentScheduledAtUtc,
        queuePosition: entry.queuePosition,
        estimatedWaitMinutes: entry.estimatedWaitMinutes + delayMinutes,
        arrivalStatus: entry.arrivalStatus,
      );
    }
    return List.unmodifiable(_queue);
  }

  void _reindexQueue() {
    for (var i = 0; i < _queue.length; i++) {
      final entry = _queue[i];
      _queue[i] = DoctorQueueEntry(
        id: entry.id,
        appointmentId: entry.appointmentId,
        patientId: entry.patientId,
        patientName: entry.patientName,
        appointmentScheduledAtUtc: entry.appointmentScheduledAtUtc,
        queuePosition: i + 1,
        estimatedWaitMinutes: i * 25,
        arrivalStatus: entry.arrivalStatus,
      );
    }
  }
}
