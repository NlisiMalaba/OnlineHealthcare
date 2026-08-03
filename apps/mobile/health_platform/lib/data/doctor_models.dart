class DoctorDashboard {
  const DoctorDashboard({
    required this.upcomingAppointments,
    required this.recentConsultations,
    required this.pendingPrescriptions,
    required this.patients,
  });

  final List<DoctorAppointment> upcomingAppointments;
  final List<DoctorRecentConsultation> recentConsultations;
  final List<DoctorPendingPrescription> pendingPrescriptions;
  final List<DoctorPatientSummary> patients;
}

class DoctorAppointment {
  const DoctorAppointment({
    required this.appointmentId,
    required this.patientId,
    required this.patientName,
    required this.scheduledAtUtc,
    required this.consultationType,
    required this.status,
  });

  final String appointmentId;
  final String patientId;
  final String patientName;
  final DateTime scheduledAtUtc;
  final String consultationType;
  final String status;
}

class DoctorRecentConsultation {
  const DoctorRecentConsultation({
    required this.appointmentId,
    required this.patientId,
    required this.patientName,
    required this.completedAtUtc,
    required this.consultationType,
  });

  final String appointmentId;
  final String patientId;
  final String patientName;
  final DateTime completedAtUtc;
  final String consultationType;
}

class DoctorPendingPrescription {
  const DoctorPendingPrescription({
    required this.prescriptionId,
    required this.patientId,
    required this.patientName,
    required this.medicationName,
    required this.dosage,
    required this.frequency,
    required this.issuedAtUtc,
    required this.expiresAtUtc,
  });

  final String prescriptionId;
  final String patientId;
  final String patientName;
  final String medicationName;
  final String dosage;
  final String frequency;
  final DateTime issuedAtUtc;
  final DateTime expiresAtUtc;
}

class DoctorPatientSummary {
  const DoctorPatientSummary({
    required this.patientId,
    required this.patientName,
    this.lastConsultationAtUtc,
    this.activePrescriptions = const [],
  });

  final String patientId;
  final String patientName;
  final DateTime? lastConsultationAtUtc;
  final List<String> activePrescriptions;
}

class DoctorAvailabilitySlot {
  const DoctorAvailabilitySlot({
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

class DoctorQueueEntry {
  const DoctorQueueEntry({
    required this.id,
    required this.appointmentId,
    required this.patientId,
    required this.patientName,
    required this.appointmentScheduledAtUtc,
    required this.queuePosition,
    required this.estimatedWaitMinutes,
    required this.arrivalStatus,
  });

  final String id;
  final String appointmentId;
  final String patientId;
  final String patientName;
  final DateTime appointmentScheduledAtUtc;
  final int queuePosition;
  final int estimatedWaitMinutes;
  final String arrivalStatus;
}

class IssuedPrescription {
  const IssuedPrescription({
    required this.id,
    required this.patientId,
    required this.medicationName,
    required this.dosage,
    required this.frequency,
    required this.durationDays,
    required this.status,
    required this.issuedAtUtc,
    required this.expiresAtUtc,
  });

  final String id;
  final String patientId;
  final String medicationName;
  final String dosage;
  final String frequency;
  final int durationDays;
  final String status;
  final DateTime issuedAtUtc;
  final DateTime expiresAtUtc;
}

class DoctorHealthRecordView {
  const DoctorHealthRecordView({
    required this.healthRecordId,
    required this.patientId,
    required this.createdAtUtc,
    required this.entries,
  });

  final String healthRecordId;
  final String patientId;
  final DateTime createdAtUtc;
  final List<DoctorHealthRecordEntry> entries;
}

class DoctorHealthRecordEntry {
  const DoctorHealthRecordEntry({
    required this.id,
    required this.entryType,
    required this.summary,
    required this.createdAtUtc,
    required this.isVisibleToPatient,
  });

  final String id;
  final String entryType;
  final String summary;
  final DateTime createdAtUtc;
  final bool isVisibleToPatient;
}

class CreatedReferral {
  const CreatedReferral({
    required this.id,
    required this.patientId,
    required this.reason,
    required this.status,
    this.receivingDoctorId,
    this.receivingHospitalName,
  });

  final String id;
  final String patientId;
  final String reason;
  final String status;
  final String? receivingDoctorId;
  final String? receivingHospitalName;
}

class DoctorTelemedicineSession {
  const DoctorTelemedicineSession({
    required this.sessionId,
    required this.appointmentId,
    required this.channelName,
    required this.rtcToken,
    required this.mode,
    required this.recordingConsent,
    required this.recordingEnabled,
  });

  final String sessionId;
  final String appointmentId;
  final String channelName;
  final String rtcToken;
  final String mode;
  final bool recordingConsent;
  final bool recordingEnabled;
}

class LoginOutcome {
  const LoginOutcome.authenticated({required this.accessToken, required this.displayName})
      : mfaChallengeToken = null,
        requiresMfa = false;

  const LoginOutcome.mfaRequired({
    required this.mfaChallengeToken,
    required this.displayName,
  })  : accessToken = null,
        requiresMfa = true;

  final String? accessToken;
  final String? mfaChallengeToken;
  final String displayName;
  final bool requiresMfa;
}
