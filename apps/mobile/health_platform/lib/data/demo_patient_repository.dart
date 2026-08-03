import '../core/session/auth_session.dart';
import '../realtime/realtime_models.dart';
import 'models.dart';
import 'patient_repository.dart';

class DemoPatientRepository implements PatientRepository {
  DemoPatientRepository({required AuthSession session}) : _session = session;

  final AuthSession _session;

  PatientProfile _profile = PatientProfile(
    patientId: 'demo-patient-1',
    fullName: 'Tendai Moyo',
    dateOfBirth: DateTime(1992, 4, 12),
    bloodType: 'OPositive',
    knownAllergies: const ['Penicillin'],
    chronicConditions: const ['Hypertension'],
  );

  final _appointments = <PatientAppointment>[
    PatientAppointment(
      appointmentId: 'appt-physical-1',
      doctorId: 'doc-1',
      doctorName: 'Dr. Chipo Ncube',
      slotId: 'slot-physical-1',
      scheduledAtUtc: DateTime.now().toUtc().add(const Duration(hours: 3)),
      status: 'Confirmed',
      consultationType: 'Physical',
    ),
    PatientAppointment(
      appointmentId: 'appt-virtual-1',
      doctorId: 'doc-1',
      doctorName: 'Dr. Chipo Ncube',
      slotId: 'slot-virtual-1',
      scheduledAtUtc: DateTime.now().toUtc().add(const Duration(hours: 1)),
      status: 'Confirmed',
      consultationType: 'Virtual',
    ),
  ];


  final _doctors = <DoctorSearchResult>[
    DoctorSearchResult(
      doctorId: 'doc-1',
      name: 'Dr. Chipo Ncube',
      specialty: 'General Practice',
      averageRating: 4.8,
      totalReviews: 126,
      virtualFee: 25,
      physicalFee: 35,
      distanceKilometers: 2.4,
      latitude: -17.821,
      longitude: 31.041,
    ),
    DoctorSearchResult(
      doctorId: 'doc-2',
      name: 'Dr. Farai Dube',
      specialty: 'Cardiology',
      averageRating: 4.6,
      totalReviews: 84,
      virtualFee: 45,
      physicalFee: 60,
      distanceKilometers: 5.1,
      latitude: -17.835,
      longitude: 31.02,
    ),
    DoctorSearchResult(
      doctorId: 'doc-3',
      name: 'Dr. Nyasha Sibanda',
      specialty: 'Pediatrics',
      averageRating: 4.9,
      totalReviews: 201,
      virtualFee: 30,
      physicalFee: 40,
      distanceKilometers: 3.7,
      latitude: -17.81,
      longitude: 31.05,
    ),
  ];

  final _orders = <MedicationOrder>[];
  final _nextOfKin = <NextOfKinContact>[
    const NextOfKinContact(
      id: 'nok-1',
      fullName: 'Rudo Moyo',
      relationship: 'Spouse',
      phoneNumber: '+263771112233',
      email: 'rudo@example.com',
    ),
  ];

  @override
  Future<void> register({
    required String fullName,
    required String email,
    required String password,
    String? phoneNumber,
  }) async {
    _profile = _profile.copyWith(fullName: fullName);
    await _session.signIn(accessToken: 'demo-token', displayName: fullName);
  }

  @override
  Future<void> login({required String email, required String password}) async {
    await _session.signIn(
      accessToken: 'demo-token',
      displayName: _profile.fullName,
    );
  }

  @override
  Future<PatientProfile> getProfile() async => _profile;

  @override
  Future<PatientProfile> updateProfile({
    String? fullName,
    DateTime? dateOfBirth,
    String? bloodType,
    List<String>? knownAllergies,
    List<String>? chronicConditions,
  }) async {
    _profile = _profile.copyWith(
      fullName: fullName,
      dateOfBirth: dateOfBirth,
      bloodType: bloodType,
      knownAllergies: knownAllergies,
      chronicConditions: chronicConditions,
    );
    if (fullName != null) {
      await _session.signIn(accessToken: 'demo-token', displayName: fullName);
    }
    return _profile;
  }

  @override
  Future<List<DoctorSearchResult>> searchDoctors({
    String? specialty,
    double? minRating,
    double? patientLatitude,
    double? patientLongitude,
  }) async {
    return _doctors.where((d) {
      final specialtyOk =
          specialty == null || specialty.isEmpty || d.specialty.toLowerCase().contains(specialty.toLowerCase());
      final ratingOk = minRating == null || d.averageRating >= minRating;
      return specialtyOk && ratingOk;
    }).toList()
      ..sort((a, b) => (a.distanceKilometers ?? 999).compareTo(b.distanceKilometers ?? 999));
  }

  @override
  Future<List<AvailabilitySlot>> listDoctorSlots(String doctorId) async {
    return const [
      AvailabilitySlot(
        id: 'slot-1',
        dayOfWeek: 'Monday',
        startTime: '09:00',
        endTime: '12:00',
        slotDurationMinutes: 30,
        appointmentType: 'Virtual',
      ),
      AvailabilitySlot(
        id: 'slot-2',
        dayOfWeek: 'Wednesday',
        startTime: '14:00',
        endTime: '17:00',
        slotDurationMinutes: 30,
        appointmentType: 'Virtual',
      ),
      AvailabilitySlot(
        id: 'slot-3',
        dayOfWeek: 'Friday',
        startTime: '10:00',
        endTime: '13:00',
        slotDurationMinutes: 30,
        appointmentType: 'Physical',
      ),
    ];
  }

  @override
  Future<PatientAppointment> bookAppointment({
    required String doctorId,
    required String slotId,
    required DateTime scheduledAtUtc,
    required String consultationType,
  }) async {
    final doctor = _doctors.firstWhere((d) => d.doctorId == doctorId, orElse: () => _doctors.first);
    final appointment = PatientAppointment(
      appointmentId: 'appt-${_appointments.length + 1}',
      doctorId: doctor.doctorId,
      doctorName: doctor.name,
      slotId: slotId,
      scheduledAtUtc: scheduledAtUtc,
      status: 'Confirmed',
      consultationType: consultationType,
    );
    _appointments.insert(0, appointment);
    return appointment;
  }

  @override
  Future<List<PatientAppointment>> listAppointments() async => List.unmodifiable(_appointments);

  @override
  Future<void> cancelAppointment(String appointmentId, {String? reason}) async {
    final index = _appointments.indexWhere((a) => a.appointmentId == appointmentId);
    if (index >= 0) {
      final current = _appointments[index];
      _appointments[index] = PatientAppointment(
        appointmentId: current.appointmentId,
        doctorId: current.doctorId,
        doctorName: current.doctorName,
        slotId: current.slotId,
        scheduledAtUtc: current.scheduledAtUtc,
        status: 'Cancelled',
        consultationType: current.consultationType,
      );
    }
  }

  @override
  Future<TelemedicineJoinResult> joinTelemedicine(String appointmentId, {String mode = 'Video'}) async {
    return TelemedicineJoinResult(
      sessionId: 'session-$appointmentId',
      appointmentId: appointmentId,
      channelName: 'demo-channel',
      rtcToken: 'demo-rtc-token',
      mode: mode,
    );
  }

  @override
  Future<PatientQueueEntry> joinClinicQueue(String appointmentId) async {
    final appointment = _appointments.firstWhere(
      (a) => a.appointmentId == appointmentId,
      orElse: () => throw StateError('Appointment not found.'),
    );
    if (!appointment.consultationType.toLowerCase().contains('physical')) {
      throw StateError('Only physical appointments can join the clinic queue.');
    }
    return PatientQueueEntry(
      id: 'queue-$appointmentId',
      appointmentId: appointmentId,
      patientId: _profile.patientId,
      doctorId: appointment.doctorId,
      patientName: _profile.fullName,
      appointmentScheduledAtUtc: appointment.scheduledAtUtc,
      queuePosition: 4,
      estimatedWaitMinutes: 75,
      arrivalStatus: 'arrived',
      joinedAtUtc: DateTime.now().toUtc(),
    );
  }

  @override
  Future<List<PrescriptionItem>> listPrescriptions() async {
    return [
      PrescriptionItem(
        id: 'rx-1',
        medicationName: 'Amlodipine',
        dosage: '5mg',
        frequency: 'Once daily',
        durationDays: 30,
        status: 'active',
        issuedAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 2)),
        expiresAtUtc: DateTime.now().toUtc().add(const Duration(days: 28)),
        specialInstructions: 'Take in the morning',
      ),
      PrescriptionItem(
        id: 'rx-2',
        medicationName: 'Paracetamol',
        dosage: '500mg',
        frequency: 'Every 8 hours as needed',
        durationDays: 5,
        status: 'dispensed',
        issuedAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 10)),
        expiresAtUtc: DateTime.now().toUtc().add(const Duration(days: 20)),
      ),
    ];
  }

  @override
  Future<List<PharmacySearchResult>> searchPharmacies({String? medicationSku}) async {
    return const [
      PharmacySearchResult(
        pharmacyId: 'pharm-1',
        name: 'Avondale Pharmacy',
        address: 'Avondale, Harare',
        hasStock: true,
        distanceKilometers: 1.8,
      ),
      PharmacySearchResult(
        pharmacyId: 'pharm-2',
        name: 'Borrowdale Meds',
        address: 'Borrowdale, Harare',
        hasStock: true,
        distanceKilometers: 4.2,
      ),
    ];
  }

  @override
  Future<MedicationOrder> placeMedicationOrder({
    required String prescriptionId,
    required String pharmacyId,
    required String medicationSku,
  }) async {
    final pharmacy = (await searchPharmacies()).firstWhere((p) => p.pharmacyId == pharmacyId);
    final rx = (await listPrescriptions()).firstWhere((p) => p.id == prescriptionId);
    final order = MedicationOrder(
      id: 'order-${_orders.length + 1}',
      prescriptionId: prescriptionId,
      pharmacyName: pharmacy.name,
      medicationName: rx.medicationName,
      status: 'Pending',
      createdAtUtc: DateTime.now().toUtc(),
    );
    _orders.insert(0, order);
    return order;
  }

  @override
  Future<AdherenceSummary> getAdherenceSummary({String period = 'Weekly'}) async {
    final next = DateTime.now().toUtc().add(const Duration(hours: 3));
    return AdherenceSummary(
      period: period,
      totalDoses: 14,
      takenDoses: 11,
      missedDoses: 2,
      adherenceRate: 0.79,
      schedules: [
        AdherenceSchedule(
          scheduleId: 'sched-1',
          medicationName: 'Amlodipine',
          status: 'Active',
          adherenceRate: 0.85,
          nextDoseAtUtc: next,
        ),
      ],
    );
  }

  @override
  Future<void> confirmDose({required String scheduleId, required DateTime scheduledAtUtc}) async {}

  @override
  Future<HealthRecordView> getHealthRecord() async {
    return HealthRecordView(
      healthRecordId: 'hr-1',
      patientId: _profile.patientId,
      createdAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 120)),
      entries: [
        HealthRecordEntry(
          id: 'entry-1',
          entryType: 'ConsultationSummary',
          summary: 'Virtual consult — blood pressure review; continue amlodipine.',
          createdAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 2)),
        ),
        HealthRecordEntry(
          id: 'entry-2',
          entryType: 'Prescription',
          summary: 'Amlodipine 5mg once daily for 30 days.',
          createdAtUtc: DateTime.now().toUtc().subtract(const Duration(days: 2)),
        ),
      ],
    );
  }

  @override
  Future<List<NextOfKinContact>> listNextOfKin() async => List.unmodifiable(_nextOfKin);

  @override
  Future<NextOfKinContact> addNextOfKin({
    required String fullName,
    required String relationship,
    required String phoneNumber,
    String? email,
    bool isMentalHealthContact = false,
  }) async {
    if (_nextOfKin.length >= 3) {
      throw StateError('Maximum of 3 next-of-kin contacts allowed.');
    }
    final contact = NextOfKinContact(
      id: 'nok-${_nextOfKin.length + 1}',
      fullName: fullName,
      relationship: relationship,
      phoneNumber: phoneNumber,
      email: email,
      isMentalHealthContact: isMentalHealthContact,
    );
    _nextOfKin.add(contact);
    return contact;
  }

  @override
  Future<void> deleteNextOfKin(String contactId) async {
    _nextOfKin.removeWhere((c) => c.id == contactId);
  }
}
