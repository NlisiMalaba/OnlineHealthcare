class PatientProfile {
  const PatientProfile({
    required this.patientId,
    required this.fullName,
    this.dateOfBirth,
    this.bloodType,
    this.knownAllergies = const [],
    this.chronicConditions = const [],
    this.profilePhotoUrl,
  });

  final String patientId;
  final String fullName;
  final DateTime? dateOfBirth;
  final String? bloodType;
  final List<String> knownAllergies;
  final List<String> chronicConditions;
  final String? profilePhotoUrl;

  PatientProfile copyWith({
    String? fullName,
    DateTime? dateOfBirth,
    String? bloodType,
    List<String>? knownAllergies,
    List<String>? chronicConditions,
  }) {
    return PatientProfile(
      patientId: patientId,
      fullName: fullName ?? this.fullName,
      dateOfBirth: dateOfBirth ?? this.dateOfBirth,
      bloodType: bloodType ?? this.bloodType,
      knownAllergies: knownAllergies ?? this.knownAllergies,
      chronicConditions: chronicConditions ?? this.chronicConditions,
      profilePhotoUrl: profilePhotoUrl,
    );
  }
}

class DoctorSearchResult {
  const DoctorSearchResult({
    required this.doctorId,
    required this.name,
    required this.specialty,
    required this.averageRating,
    required this.totalReviews,
    required this.virtualFee,
    required this.physicalFee,
    this.distanceKilometers,
    this.latitude,
    this.longitude,
  });

  final String doctorId;
  final String name;
  final String specialty;
  final double averageRating;
  final int totalReviews;
  final double virtualFee;
  final double physicalFee;
  final double? distanceKilometers;
  final double? latitude;
  final double? longitude;
}

class AvailabilitySlot {
  const AvailabilitySlot({
    required this.id,
    required this.dayOfWeek,
    required this.startTime,
    required this.endTime,
    required this.slotDurationMinutes,
    required this.appointmentType,
  });

  final String id;
  final String dayOfWeek;
  final String startTime;
  final String endTime;
  final int slotDurationMinutes;
  final String appointmentType;
}

class PatientAppointment {
  const PatientAppointment({
    required this.appointmentId,
    required this.doctorId,
    required this.doctorName,
    required this.slotId,
    required this.scheduledAtUtc,
    required this.status,
    required this.consultationType,
  });

  final String appointmentId;
  final String doctorId;
  final String doctorName;
  final String slotId;
  final DateTime scheduledAtUtc;
  final String status;
  final String consultationType;
}

class TelemedicineJoinResult {
  const TelemedicineJoinResult({
    required this.sessionId,
    required this.appointmentId,
    required this.channelName,
    required this.rtcToken,
    required this.mode,
  });

  final String sessionId;
  final String appointmentId;
  final String channelName;
  final String rtcToken;
  final String mode;
}

class PrescriptionItem {
  const PrescriptionItem({
    required this.id,
    required this.medicationName,
    required this.dosage,
    required this.frequency,
    required this.durationDays,
    required this.status,
    required this.issuedAtUtc,
    required this.expiresAtUtc,
    this.specialInstructions,
  });

  final String id;
  final String medicationName;
  final String dosage;
  final String frequency;
  final int durationDays;
  final String status;
  final DateTime issuedAtUtc;
  final DateTime expiresAtUtc;
  final String? specialInstructions;
}

class PharmacySearchResult {
  const PharmacySearchResult({
    required this.pharmacyId,
    required this.name,
    required this.address,
    required this.hasStock,
    this.distanceKilometers,
  });

  final String pharmacyId;
  final String name;
  final String address;
  final bool hasStock;
  final double? distanceKilometers;
}

class MedicationOrder {
  const MedicationOrder({
    required this.id,
    required this.prescriptionId,
    required this.pharmacyName,
    required this.medicationName,
    required this.status,
    required this.createdAtUtc,
  });

  final String id;
  final String prescriptionId;
  final String pharmacyName;
  final String medicationName;
  final String status;
  final DateTime createdAtUtc;
}

class AdherenceSummary {
  const AdherenceSummary({
    required this.period,
    required this.totalDoses,
    required this.takenDoses,
    required this.missedDoses,
    required this.adherenceRate,
    required this.schedules,
  });

  final String period;
  final int totalDoses;
  final int takenDoses;
  final int missedDoses;
  final double adherenceRate;
  final List<AdherenceSchedule> schedules;
}

class AdherenceSchedule {
  const AdherenceSchedule({
    required this.scheduleId,
    required this.medicationName,
    required this.status,
    required this.adherenceRate,
    this.nextDoseAtUtc,
  });

  final String scheduleId;
  final String medicationName;
  final String status;
  final double adherenceRate;
  final DateTime? nextDoseAtUtc;
}

class HealthRecordView {
  const HealthRecordView({
    required this.healthRecordId,
    required this.patientId,
    required this.createdAtUtc,
    required this.entries,
  });

  final String healthRecordId;
  final String patientId;
  final DateTime createdAtUtc;
  final List<HealthRecordEntry> entries;
}

class HealthRecordEntry {
  const HealthRecordEntry({
    required this.id,
    required this.entryType,
    required this.summary,
    required this.createdAtUtc,
  });

  final String id;
  final String entryType;
  final String summary;
  final DateTime createdAtUtc;
}

class NextOfKinContact {
  const NextOfKinContact({
    required this.id,
    required this.fullName,
    required this.relationship,
    required this.phoneNumber,
    this.email,
    this.isMentalHealthContact = false,
  });

  final String id;
  final String fullName;
  final String relationship;
  final String phoneNumber;
  final String? email;
  final bool isMentalHealthContact;
}
