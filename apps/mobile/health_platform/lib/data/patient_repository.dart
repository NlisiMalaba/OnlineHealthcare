import 'models.dart';
import '../realtime/realtime_models.dart';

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

  Future<PatientQueueEntry> joinClinicQueue(String appointmentId);

  Future<List<PrescriptionItem>> listPrescriptions();

  Future<List<PharmacySearchResult>> searchPharmacies({String? medicationSku});

  Future<MedicationOrder> placeMedicationOrder({
    required String prescriptionId,
    required String pharmacyId,
    required String medicationSku,
  });

  Future<AdherenceSummary> getAdherenceSummary({String period = 'Weekly'});

  Future<void> confirmDose({required String scheduleId, required DateTime scheduledAtUtc});

  Future<HealthRecordView> getHealthRecord();

  Future<List<NextOfKinContact>> listNextOfKin();

  Future<NextOfKinContact> addNextOfKin({
    required String fullName,
    required String relationship,
    required String phoneNumber,
    String? email,
    bool isMentalHealthContact = false,
  });

  Future<void> deleteNextOfKin(String contactId);
}
