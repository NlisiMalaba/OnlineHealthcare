import 'doctor_models.dart';

abstract class DoctorRepository {
  Future<LoginOutcome> login({
    required String email,
    required String password,
  });

  Future<LoginOutcome> completeMfa({
    required String mfaChallengeToken,
    required String twoFactorCode,
    String twoFactorProvider = 'Authenticator',
  });

  Future<DoctorDashboard> getDashboard();

  Future<List<DoctorAvailabilitySlot>> listMyAvailabilitySlots();

  Future<DoctorAppointment> rescheduleAppointment({
    required String appointmentId,
    required String newSlotId,
    required DateTime newScheduledAtUtc,
  });

  Future<DoctorTelemedicineSession> joinTelemedicine(
    String appointmentId, {
    String mode = 'Video',
  });

  Future<DoctorTelemedicineSession> enableRecording(String appointmentId);

  Future<void> endTelemedicine(String appointmentId);

  Future<IssuedPrescription> issuePrescription({
    required String patientId,
    required String medicationName,
    required String dosage,
    required String frequency,
    required int durationDays,
    String? specialInstructions,
    String? appointmentId,
  });

  Future<DoctorHealthRecordView> getPatientHealthRecord(String patientId);

  Future<DoctorHealthRecordEntry> addConsultationNote({
    required String healthRecordId,
    required String notes,
    String? appointmentId,
    bool isVisibleToPatient = true,
  });
}
