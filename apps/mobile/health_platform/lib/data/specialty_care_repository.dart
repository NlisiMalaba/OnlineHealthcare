import 'specialty_models.dart';

abstract class SpecialtyCareRepository {
  Future<List<HealthGoalItem>> listHealthGoals();

  Future<HealthGoalItem> createHealthGoal({
    required String metricType,
    required double targetValue,
    String? unit,
    String? customLabel,
  });

  Future<WellnessEntryItem> recordWellnessEntry({
    required String metricType,
    required double value,
    String? goalId,
  });

  Future<List<WellnessEntryItem>> listWellnessEntries({String? metricType});

  Future<List<CarePlanItem>> listCarePlans();

  Future<CarePlanItem> completeCarePlanTask({
    required String carePlanId,
    required String taskId,
  });

  Future<MoodLogSubmitResult> createMoodLog({
    required int rating,
    String? notes,
  });

  Future<List<MoodLogItem>> listMoodLogs();

  Future<List<({DateTime at, int rating})>> getMoodChart();

  Future<AntenatalRecordItem> createAntenatalRecord({
    required DateTime estimatedDueDate,
    required int gestationalAgeWeeks,
    required String obstetricDoctorId,
  });

  Future<AntenatalRecordItem?> getCurrentAntenatalRecord();

  Future<BirthPlanItem> upsertBirthPlan({
    required String antenatalRecordId,
    String? labourPreferences,
    String? deliveryMethod,
    String? painManagement,
    String? postnatalCare,
    bool create = false,
  });

  Future<BirthPlanItem?> getBirthPlan(String antenatalRecordId);

  Future<List<ChildProfileItem>> listChildProfiles();

  Future<ChildProfileItem> createChildProfile({
    required String fullName,
    required DateTime dateOfBirth,
    String? bloodType,
    List<String> knownAllergies = const [],
  });

  Future<GrowthEntryItem> recordGrowthEntry({
    required String childProfileId,
    double? heightCm,
    double? weightKg,
    String? milestoneNote,
  });

  Future<List<GrowthEntryItem>> listGrowthEntries(String childProfileId);

  Future<List<VaccinationScheduleItem>> listVaccinationSchedule(String childProfileId);

  Future<SecondOpinionItem> requestSecondOpinion({
    required String consultingDoctorId,
    required List<String> sharedSections,
  });

  Future<List<SecondOpinionItem>> listSecondOpinions();
}
