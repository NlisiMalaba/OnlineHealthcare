import 'models.dart';

abstract class PatientRepository {
  Future<void> register({
    required String fullName,
    required String email,
    required String password,
    String? phoneNumber,
  });

  Future<void> login({
    required String email,
    required String password,
  });

  Future<PatientProfile> getProfile();

  Future<PatientProfile> updateProfile({
    String? fullName,
    DateTime? dateOfBirth,
    String? bloodType,
    List<String>? knownAllergies,
    List<String>? chronicConditions,
  });

  Future<List<DoctorSearchResult>> searchDoctors({
    String? specialty,
    double? minRating,
    double? patientLatitude,
    double? patientLongitude,
  });

  Future<List<AvailabilitySlot>> listDoctorSlots(String doctorId);

  Future<PatientAppointment> bookAppointment({
    required String doctorId,
    required String slotId,
    required DateTime scheduledAtUtc,
    required String consultationType,
  });

  Future<List<PatientAppointment>> listAppointments();

  Future<void> cancelAppointment(String appointmentId, {String? reason});

  Future<TelemedicineJoinResult> joinTelemedicine(String appointmentId, {String mode = 'Video'});

  Future<List<PrescriptionItem>> listPrescriptions();

  Future<HealthRecordView> getHealthRecord();
}
