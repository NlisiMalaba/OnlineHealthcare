import 'ai_models.dart';

class HealthGoalItem {
  const HealthGoalItem({
    required this.id,
    required this.metricType,
    required this.targetValue,
    required this.unit,
    required this.status,
    this.customLabel,
  });

  final String id;
  final String metricType;
  final double targetValue;
  final String unit;
  final String status;
  final String? customLabel;
}

class WellnessEntryItem {
  const WellnessEntryItem({
    required this.id,
    required this.metricType,
    required this.value,
    required this.recordedAtUtc,
    this.goalId,
    this.goalProgress = const [],
  });

  final String id;
  final String metricType;
  final double value;
  final DateTime recordedAtUtc;
  final String? goalId;
  final List<GoalProgressItem> goalProgress;
}

class GoalProgressItem {
  const GoalProgressItem({
    required this.goalId,
    required this.metricType,
    required this.targetValue,
    required this.currentValue,
    required this.unit,
    required this.progressPercent,
    required this.isAchieved,
    this.customLabel,
  });

  final String goalId;
  final String metricType;
  final double targetValue;
  final double currentValue;
  final String unit;
  final double progressPercent;
  final bool isAchieved;
  final String? customLabel;
}

class CarePlanItem {
  const CarePlanItem({
    required this.id,
    required this.condition,
    required this.status,
    required this.tasks,
    required this.percentComplete,
    required this.nextReviewAt,
  });

  final String id;
  final String condition;
  final String status;
  final List<CarePlanTaskItem> tasks;
  final double percentComplete;
  final DateTime nextReviewAt;
}

class CarePlanTaskItem {
  const CarePlanTaskItem({
    required this.id,
    required this.title,
    required this.dueDate,
    required this.isCompleted,
    this.description,
  });

  final String id;
  final String title;
  final DateTime dueDate;
  final bool isCompleted;
  final String? description;
}

class MoodLogItem {
  const MoodLogItem({
    required this.id,
    required this.rating,
    required this.loggedAtUtc,
    this.notes,
  });

  final String id;
  final int rating;
  final DateTime loggedAtUtc;
  final String? notes;
}

class MoodLogSubmitResult {
  const MoodLogSubmitResult({
    required this.moodLog,
    required this.crisisProtocol,
    required this.promptTherapyBooking,
  });

  final MoodLogItem moodLog;
  final CrisisProtocolResult crisisProtocol;
  final bool promptTherapyBooking;
}

class AntenatalRecordItem {
  const AntenatalRecordItem({
    required this.id,
    required this.estimatedDueDate,
    required this.gestationalAgeWeeks,
    required this.obstetricDoctorId,
    required this.status,
    required this.recommendedCheckups,
    this.nextReminderAtUtc,
  });

  final String id;
  final DateTime estimatedDueDate;
  final int gestationalAgeWeeks;
  final String obstetricDoctorId;
  final String status;
  final List<AntenatalCheckupItem> recommendedCheckups;
  final DateTime? nextReminderAtUtc;
}

class AntenatalCheckupItem {
  const AntenatalCheckupItem({
    required this.id,
    required this.gestationalAgeWeeks,
    required this.recommendedDate,
    required this.description,
  });

  final String id;
  final int gestationalAgeWeeks;
  final DateTime recommendedDate;
  final String description;
}

class BirthPlanItem {
  const BirthPlanItem({
    required this.id,
    required this.antenatalRecordId,
    this.labourPreferences,
    this.deliveryMethod,
    this.painManagement,
    this.postnatalCare,
  });

  final String id;
  final String antenatalRecordId;
  final String? labourPreferences;
  final String? deliveryMethod;
  final String? painManagement;
  final String? postnatalCare;
}

class ChildProfileItem {
  const ChildProfileItem({
    required this.id,
    required this.fullName,
    required this.dateOfBirth,
    required this.healthRecordId,
    this.bloodType,
    this.knownAllergies = const [],
  });

  final String id;
  final String fullName;
  final DateTime dateOfBirth;
  final String healthRecordId;
  final String? bloodType;
  final List<String> knownAllergies;
}

class GrowthEntryItem {
  const GrowthEntryItem({
    required this.id,
    required this.childProfileId,
    required this.recordedAtUtc,
    required this.ageMonthsAtRecording,
    required this.isOutOfRange,
    this.heightCm,
    this.weightKg,
    this.milestoneNote,
    this.heightStatus,
    this.weightStatus,
  });

  final String id;
  final String childProfileId;
  final DateTime recordedAtUtc;
  final int ageMonthsAtRecording;
  final bool isOutOfRange;
  final double? heightCm;
  final double? weightKg;
  final String? milestoneNote;
  final String? heightStatus;
  final String? weightStatus;
}

class VaccinationScheduleItem {
  const VaccinationScheduleItem({
    required this.vaccineName,
    required this.dueDate,
    required this.status,
  });

  final String vaccineName;
  final DateTime dueDate;
  final String status;
}

class SecondOpinionItem {
  const SecondOpinionItem({
    required this.id,
    required this.consultingDoctorId,
    required this.sharedSections,
    required this.status,
    required this.createdAtUtc,
    this.clinicalNotes,
    this.declineReason,
    this.accessGrantedAtUtc,
    this.accessRevokedAtUtc,
  });

  final String id;
  final String consultingDoctorId;
  final List<String> sharedSections;
  final String status;
  final DateTime createdAtUtc;
  final String? clinicalNotes;
  final String? declineReason;
  final DateTime? accessGrantedAtUtc;
  final DateTime? accessRevokedAtUtc;
}
