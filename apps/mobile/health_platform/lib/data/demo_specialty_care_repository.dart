import 'ai_models.dart';
import 'specialty_care_repository.dart';
import 'specialty_models.dart';

class DemoSpecialtyCareRepository implements SpecialtyCareRepository {
  final _goals = <HealthGoalItem>[
    const HealthGoalItem(
      id: 'goal-1',
      metricType: 'Steps',
      targetValue: 8000,
      unit: 'steps',
      status: 'Active',
    ),
    const HealthGoalItem(
      id: 'goal-2',
      metricType: 'WaterMl',
      targetValue: 2000,
      unit: 'ml',
      status: 'Active',
    ),
  ];

  final _entries = <WellnessEntryItem>[];
  final _moodLogs = <MoodLogItem>[];
  AntenatalRecordItem? _antenatal;
  BirthPlanItem? _birthPlan;
  final _children = <ChildProfileItem>[];
  final _growth = <String, List<GrowthEntryItem>>{};
  final _secondOpinions = <SecondOpinionItem>[];

  final _carePlans = <CarePlanItem>[
    CarePlanItem(
      id: 'cp-1',
      condition: 'Hypertension',
      status: 'Active',
      percentComplete: 33,
      nextReviewAt: DateTime.now().toUtc().add(const Duration(days: 14)),
      tasks: [
        CarePlanTaskItem(
          id: 'cpt-1',
          title: 'Measure blood pressure',
          dueDate: DateTime.now().toUtc(),
          isCompleted: true,
        ),
        CarePlanTaskItem(
          id: 'cpt-2',
          title: 'Take evening medication',
          dueDate: DateTime.now().toUtc().add(const Duration(days: 1)),
          isCompleted: false,
        ),
        CarePlanTaskItem(
          id: 'cpt-3',
          title: 'Log sodium intake',
          dueDate: DateTime.now().toUtc().add(const Duration(days: 2)),
          isCompleted: false,
        ),
      ],
    ),
  ];

  static const _crisisKeywords = [
    'suicide',
    'suicidal',
    'kill myself',
    'want to die',
    'self-harm',
    'self harm',
  ];

  CrisisProtocolResult _crisisFrom(String? notes) {
    final text = (notes ?? '').toLowerCase();
    if (!_crisisKeywords.any(text.contains)) {
      return const CrisisProtocolResult.notTriggered();
    }
    return const CrisisProtocolResult(
      triggered: true,
      emergencyServicesPrompt:
          'If you are in immediate danger, contact your local emergency services now.',
      helplines: [
        CrisisHelpline(name: '988 Suicide and Crisis Lifeline', phoneNumber: '988'),
        CrisisHelpline(name: 'Emergency Services', phoneNumber: '112'),
      ],
      mentalHealthContactsNotified: 1,
    );
  }

  @override
  Future<List<HealthGoalItem>> listHealthGoals() async => List.unmodifiable(_goals);

  @override
  Future<HealthGoalItem> createHealthGoal({
    required String metricType,
    required double targetValue,
    String? unit,
    String? customLabel,
  }) async {
    final goal = HealthGoalItem(
      id: 'goal-${DateTime.now().millisecondsSinceEpoch}',
      metricType: metricType,
      targetValue: targetValue,
      unit: unit ?? _defaultUnit(metricType),
      status: 'Active',
      customLabel: customLabel,
    );
    _goals.insert(0, goal);
    return goal;
  }

  String _defaultUnit(String metricType) => switch (metricType) {
        'Steps' => 'steps',
        'Weight' => 'kg',
        'SleepHours' => 'hours',
        'WaterMl' => 'ml',
        _ => 'units',
      };

  @override
  Future<WellnessEntryItem> recordWellnessEntry({
    required String metricType,
    required double value,
    String? goalId,
  }) async {
    final matchingGoals = _goals.where((g) => g.metricType == metricType && g.status == 'Active');
    final progress = matchingGoals
        .map(
          (g) => GoalProgressItem(
            goalId: g.id,
            metricType: g.metricType,
            targetValue: g.targetValue,
            currentValue: value,
            unit: g.unit,
            progressPercent: (value / g.targetValue * 100).clamp(0, 100),
            isAchieved: value >= g.targetValue,
            customLabel: g.customLabel,
          ),
        )
        .toList();
    final entry = WellnessEntryItem(
      id: 'we-${DateTime.now().millisecondsSinceEpoch}',
      metricType: metricType,
      value: value,
      recordedAtUtc: DateTime.now().toUtc(),
      goalId: goalId,
      goalProgress: progress,
    );
    _entries.insert(0, entry);
    return entry;
  }

  @override
  Future<List<WellnessEntryItem>> listWellnessEntries({String? metricType}) async {
    if (metricType == null) return List.unmodifiable(_entries);
    return _entries.where((e) => e.metricType == metricType).toList();
  }

  @override
  Future<List<CarePlanItem>> listCarePlans() async => List.unmodifiable(_carePlans);

  @override
  Future<CarePlanItem> completeCarePlanTask({
    required String carePlanId,
    required String taskId,
  }) async {
    final index = _carePlans.indexWhere((p) => p.id == carePlanId);
    if (index < 0) throw StateError('Care plan not found.');
    final plan = _carePlans[index];
    final tasks = plan.tasks
        .map(
          (t) => t.id == taskId
              ? CarePlanTaskItem(
                  id: t.id,
                  title: t.title,
                  dueDate: t.dueDate,
                  isCompleted: true,
                  description: t.description,
                )
              : t,
        )
        .toList();
    final completed = tasks.where((t) => t.isCompleted).length;
    final updated = CarePlanItem(
      id: plan.id,
      condition: plan.condition,
      status: plan.status,
      tasks: tasks,
      percentComplete: completed / tasks.length * 100,
      nextReviewAt: plan.nextReviewAt,
    );
    _carePlans[index] = updated;
    return updated;
  }

  @override
  Future<MoodLogSubmitResult> createMoodLog({
    required int rating,
    String? notes,
  }) async {
    final log = MoodLogItem(
      id: 'mood-${DateTime.now().millisecondsSinceEpoch}',
      rating: rating,
      loggedAtUtc: DateTime.now().toUtc(),
      notes: notes,
    );
    _moodLogs.insert(0, log);
    final lastThree = _moodLogs.take(3).toList();
    final promptTherapy = lastThree.length == 3 && lastThree.every((m) => m.rating == 1);
    return MoodLogSubmitResult(
      moodLog: log,
      crisisProtocol: _crisisFrom(notes),
      promptTherapyBooking: promptTherapy,
    );
  }

  @override
  Future<List<MoodLogItem>> listMoodLogs() async => List.unmodifiable(_moodLogs);

  @override
  Future<List<({DateTime at, int rating})>> getMoodChart() async =>
      _moodLogs.map((m) => (at: m.loggedAtUtc, rating: m.rating)).toList();

  @override
  Future<AntenatalRecordItem> createAntenatalRecord({
    required DateTime estimatedDueDate,
    required int gestationalAgeWeeks,
    required String obstetricDoctorId,
  }) async {
    final id = 'anc-${DateTime.now().millisecondsSinceEpoch}';
    _antenatal = AntenatalRecordItem(
      id: id,
      estimatedDueDate: estimatedDueDate,
      gestationalAgeWeeks: gestationalAgeWeeks,
      obstetricDoctorId: obstetricDoctorId,
      status: 'Active',
      nextReminderAtUtc: DateTime.now().toUtc().add(const Duration(days: 7)),
      recommendedCheckups: [
        AntenatalCheckupItem(
          id: 'chk-1',
          gestationalAgeWeeks: gestationalAgeWeeks + 4,
          recommendedDate: DateTime.now().toUtc().add(const Duration(days: 28)),
          description: 'Routine antenatal checkup',
        ),
        AntenatalCheckupItem(
          id: 'chk-2',
          gestationalAgeWeeks: gestationalAgeWeeks + 8,
          recommendedDate: DateTime.now().toUtc().add(const Duration(days: 56)),
          description: 'Growth scan and vitals',
        ),
      ],
    );
    return _antenatal!;
  }

  @override
  Future<AntenatalRecordItem?> getCurrentAntenatalRecord() async => _antenatal;

  @override
  Future<BirthPlanItem> upsertBirthPlan({
    required String antenatalRecordId,
    String? labourPreferences,
    String? deliveryMethod,
    String? painManagement,
    String? postnatalCare,
    bool create = false,
  }) async {
    _birthPlan = BirthPlanItem(
      id: _birthPlan?.id ?? 'bp-${DateTime.now().millisecondsSinceEpoch}',
      antenatalRecordId: antenatalRecordId,
      labourPreferences: labourPreferences,
      deliveryMethod: deliveryMethod,
      painManagement: painManagement,
      postnatalCare: postnatalCare,
    );
    return _birthPlan!;
  }

  @override
  Future<BirthPlanItem?> getBirthPlan(String antenatalRecordId) async =>
      _birthPlan?.antenatalRecordId == antenatalRecordId ? _birthPlan : null;

  @override
  Future<List<ChildProfileItem>> listChildProfiles() async => List.unmodifiable(_children);

  @override
  Future<ChildProfileItem> createChildProfile({
    required String fullName,
    required DateTime dateOfBirth,
    String? bloodType,
    List<String> knownAllergies = const [],
  }) async {
    final child = ChildProfileItem(
      id: 'child-${DateTime.now().millisecondsSinceEpoch}',
      fullName: fullName,
      dateOfBirth: dateOfBirth,
      bloodType: bloodType,
      knownAllergies: knownAllergies,
      healthRecordId: 'hr-child-${DateTime.now().millisecondsSinceEpoch}',
    );
    _children.insert(0, child);
    _growth[child.id] = [];
    return child;
  }

  @override
  Future<GrowthEntryItem> recordGrowthEntry({
    required String childProfileId,
    double? heightCm,
    double? weightKg,
    String? milestoneNote,
  }) async {
    final child = _children.firstWhere((c) => c.id == childProfileId);
    final ageMonths = DateTime.now().difference(child.dateOfBirth).inDays ~/ 30;
    final outOfRange = (weightKg != null && (weightKg < 2 || weightKg > 40)) ||
        (heightCm != null && (heightCm < 40 || heightCm > 150));
    final entry = GrowthEntryItem(
      id: 'ge-${DateTime.now().millisecondsSinceEpoch}',
      childProfileId: childProfileId,
      heightCm: heightCm,
      weightKg: weightKg,
      milestoneNote: milestoneNote,
      recordedAtUtc: DateTime.now().toUtc(),
      ageMonthsAtRecording: ageMonths,
      isOutOfRange: outOfRange,
      heightStatus: outOfRange ? 'OutOfRange' : 'WithinRange',
      weightStatus: outOfRange ? 'OutOfRange' : 'WithinRange',
    );
    _growth.putIfAbsent(childProfileId, () => []).insert(0, entry);
    return entry;
  }

  @override
  Future<List<GrowthEntryItem>> listGrowthEntries(String childProfileId) async =>
      List.unmodifiable(_growth[childProfileId] ?? const []);

  @override
  Future<List<VaccinationScheduleItem>> listVaccinationSchedule(String childProfileId) async => [
        VaccinationScheduleItem(
          vaccineName: 'BCG',
          dueDate: DateTime.now().toUtc().subtract(const Duration(days: 30)),
          status: 'Due',
        ),
        VaccinationScheduleItem(
          vaccineName: 'Pentavalent 1',
          dueDate: DateTime.now().toUtc().add(const Duration(days: 14)),
          status: 'Upcoming',
        ),
        VaccinationScheduleItem(
          vaccineName: 'Measles',
          dueDate: DateTime.now().toUtc().add(const Duration(days: 180)),
          status: 'Scheduled',
        ),
      ];

  @override
  Future<SecondOpinionItem> requestSecondOpinion({
    required String consultingDoctorId,
    required List<String> sharedSections,
  }) async {
    final item = SecondOpinionItem(
      id: 'so-${DateTime.now().millisecondsSinceEpoch}',
      consultingDoctorId: consultingDoctorId,
      sharedSections: sharedSections,
      status: 'Pending',
      createdAtUtc: DateTime.now().toUtc(),
      accessGrantedAtUtc: DateTime.now().toUtc(),
    );
    _secondOpinions.insert(0, item);
    return item;
  }

  @override
  Future<List<SecondOpinionItem>> listSecondOpinions() async => List.unmodifiable(_secondOpinions);
}
