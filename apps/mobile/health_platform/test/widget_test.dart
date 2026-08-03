import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:provider/provider.dart';
import 'package:shared_preferences/shared_preferences.dart';

import 'package:health_platform/core/session/auth_session.dart';
import 'package:health_platform/data/ai_assistant_repository.dart';
import 'package:health_platform/data/demo_ai_assistant_repository.dart';
import 'package:health_platform/data/demo_doctor_repository.dart';
import 'package:health_platform/data/demo_patient_repository.dart';
import 'package:health_platform/data/demo_specialty_care_repository.dart';
import 'package:health_platform/data/doctor_repository.dart';
import 'package:health_platform/data/patient_repository.dart';
import 'package:health_platform/data/specialty_care_repository.dart';
import 'package:health_platform/features/ai_assistant/ai_assistant_page.dart';
import 'package:health_platform/features/ai_assistant/voice_input_service.dart';
import 'package:health_platform/features/auth/login_page.dart';
import 'package:health_platform/features/emergency/emergency_api_client.dart';
import 'package:health_platform/features/home/doctor_shell.dart';
import 'package:health_platform/features/home/patient_shell.dart';
import 'package:health_platform/features/mental_health/mood_tracking_page.dart';
import 'package:health_platform/features/notifications/notifications_page.dart';
import 'package:health_platform/features/queue/patient_queue_page.dart';
import 'package:health_platform/features/specialty/specialty_hub_page.dart';
import 'package:health_platform/features/telemedicine/telemedicine_session_page.dart';
import 'package:health_platform/features/wellness/wellness_page.dart';
import 'package:health_platform/main.dart';
import 'package:health_platform/realtime/notification_inbox.dart';
import 'package:health_platform/realtime/notification_realtime_client.dart';
import 'package:health_platform/realtime/queue_realtime_client.dart';
import 'package:health_platform/realtime/telemedicine_realtime_client.dart';

void main() {
  setUpAll(() {
    SharedPreferences.setMockInitialValues({});
    GoogleFonts.config.allowRuntimeFetching = false;
  });

  MultiProvider buildShellApp({
    required AuthSession session,
    PatientRepository? patientRepo,
    DoctorRepository? doctorRepo,
  }) {
    final inbox = NotificationInbox(client: DemoNotificationRealtimeClient());
    return MultiProvider(
      providers: [
        ChangeNotifierProvider.value(value: session),
        Provider<PatientRepository>.value(
          value: patientRepo ?? DemoPatientRepository(session: session),
        ),
        Provider<DoctorRepository>.value(
          value: doctorRepo ?? DemoDoctorRepository(session: session),
        ),
        Provider<AiAssistantRepository>.value(value: DemoAiAssistantRepository()),
        Provider<SpecialtyCareRepository>.value(value: DemoSpecialtyCareRepository()),
        Provider<VoiceInputService Function()>.value(value: DemoVoiceInputService.new),
        Provider<EmergencyApiClient>.value(value: StubEmergencyApiClient()),
        Provider<TelemedicineRealtimeClient Function()>.value(
          value: DemoTelemedicineRealtimeClient.new,
        ),
        Provider<QueueRealtimeClient Function()>.value(
          value: DemoQueueRealtimeClient.new,
        ),
        ChangeNotifierProvider<NotificationInbox>.value(value: inbox),
      ],
      child: MaterialApp(
        home: Consumer<AuthSession>(
          builder: (context, auth, _) {
            if (!auth.isAuthenticated) return const LoginPage();
            return auth.role == AppRole.doctor
                ? const DoctorShell()
                : const PatientShell();
          },
        ),
      ),
    );
  }

  testWidgets('login page shows sign in controls', (tester) async {
    final session = AuthSession();
    await tester.pumpWidget(buildShellApp(session: session));

    expect(find.text('Health Platform'), findsOneWidget);
    expect(find.text('Sign in'), findsOneWidget);
    expect(find.text('Doctor'), findsOneWidget);
  });

  testWidgets('demo login opens patient shell with SOS', (tester) async {
    final session = AuthSession();
    await tester.pumpWidget(buildShellApp(session: session));

    await tester.tap(find.text('Sign in'));
    await tester.pumpAndSettle();

    expect(find.textContaining('Hello,'), findsOneWidget);

    await tester.tap(find.text('SOS'));
    await tester.pumpAndSettle();
    expect(find.text('Hold for emergency help'), findsOneWidget);
  });

  testWidgets('doctor demo login opens appointments workspace', (tester) async {
    final session = AuthSession();
    await tester.pumpWidget(buildShellApp(session: session));

    await tester.tap(find.text('Doctor'));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Sign in'));
    await tester.pumpAndSettle();

    expect(find.text('Tendai Moyo'), findsWidgets);
    expect(find.text('Join session'), findsOneWidget);

    await tester.tap(find.text('Queue'));
    await tester.pumpAndSettle();
    expect(find.text('Advance'), findsOneWidget);
    expect(find.textContaining('Rudo Ncube'), findsWidgets);
  });

  testWidgets('realtime session duration and chat work in demo', (tester) async {
    final session = AuthSession();
    await session.signIn(accessToken: 't', displayName: 'Tendai');
    final repo = DemoPatientRepository(session: session);
    final appointments = await repo.listAppointments();
    final virtual = appointments.firstWhere((a) => a.consultationType == 'Virtual');

    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<PatientRepository>.value(value: repo),
          Provider<TelemedicineRealtimeClient Function()>.value(
            value: DemoTelemedicineRealtimeClient.new,
          ),
        ],
        child: MaterialApp(
          home: TelemedicineSessionPage(appointment: virtual),
        ),
      ),
    );

    await tester.pumpAndSettle();
    expect(find.textContaining('Duration'), findsOneWidget);

    await tester.enterText(find.byType(TextField), 'Hello doctor');
    await tester.tap(find.byIcon(Icons.send));
    await tester.pump();
    expect(find.text('Hello doctor'), findsOneWidget);

    await tester.pump(const Duration(seconds: 1));
    await tester.pump();
    expect(find.textContaining('00:0'), findsWidgets);
  });

  testWidgets('queue page receives live position updates', (tester) async {
    final session = AuthSession();
    await session.signIn(accessToken: 't', displayName: 'Tendai');
    final repo = DemoPatientRepository(session: session);
    final appointments = await repo.listAppointments();
    final physical = appointments.firstWhere((a) => a.consultationType == 'Physical');

    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<PatientRepository>.value(value: repo),
          Provider<QueueRealtimeClient Function()>.value(
            value: DemoQueueRealtimeClient.new,
          ),
        ],
        child: MaterialApp(
          home: PatientQueuePage(appointment: physical),
        ),
      ),
    );

    await tester.pumpAndSettle();
    expect(find.text('Clinic queue'), findsOneWidget);
    expect(find.textContaining('#'), findsWidgets);

    await tester.pump(const Duration(seconds: 8));
    await tester.pumpAndSettle();
    expect(find.textContaining('Estimated wait'), findsOneWidget);
  });

  testWidgets('notification inbox receives demo delivery', (tester) async {
    final inbox = NotificationInbox(client: DemoNotificationRealtimeClient());
    await inbox.start();
    await tester.pumpWidget(
      ChangeNotifierProvider.value(
        value: inbox,
        child: const MaterialApp(home: Scaffold(body: NotificationBellButton())),
      ),
    );
    await tester.pump();
    expect(find.byType(Badge), findsOneWidget);
    await tester.tap(find.byTooltip('Notifications'));
    await tester.pumpAndSettle();
    expect(find.text('Appointment confirmed'), findsOneWidget);
    inbox.dispose();
  });

  testWidgets('AI chat shows emergency banner on crisis keywords', (tester) async {
    final session = AuthSession();
    await session.signIn(accessToken: 't', displayName: 'Tendai');

    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<AiAssistantRepository>.value(value: DemoAiAssistantRepository()),
          Provider<VoiceInputService Function()>.value(value: DemoVoiceInputService.new),
        ],
        child: const MaterialApp(home: AiAssistantPage()),
      ),
    );

    await tester.pumpAndSettle();
    await tester.enterText(find.byType(TextField).first, 'I want to die');
    await tester.tap(find.byIcon(Icons.send));
    await tester.pumpAndSettle();

    expect(find.text('Emergency support'), findsOneWidget);
    expect(find.textContaining('emergency services'), findsWidgets);
    expect(find.text('Open SOS'), findsOneWidget);
  });

  testWidgets('symptom check returns conditions and doctors', (tester) async {
    final session = AuthSession();
    await session.signIn(accessToken: 't', displayName: 'Tendai');
    final repo = DemoAiAssistantRepository();

    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<AiAssistantRepository>.value(value: repo),
          Provider<VoiceInputService Function()>.value(value: DemoVoiceInputService.new),
        ],
        child: const MaterialApp(home: AiAssistantPage()),
      ),
    );

    await tester.pumpAndSettle();
    await tester.tap(find.text('Symptom check'));
    await tester.pumpAndSettle();

    expect(find.text('Describe your symptoms'), findsOneWidget);

    await tester.tap(find.widgetWithText(FilterChip, 'Fever'));
    await tester.pumpAndSettle();
    await tester.enterText(find.widgetWithText(TextField, 'Additional details'), 'mild headache');
    await tester.ensureVisible(find.text('Check symptoms'));
    await tester.tap(find.text('Check symptoms'));
    await tester.pumpAndSettle();

    expect(find.text('Possible conditions'), findsOneWidget);
    expect(find.textContaining('clinical review'), findsWidgets);
    expect(find.text('Recommended specialists'), findsOneWidget);
    expect(find.text('Doctors on the platform'), findsOneWidget);
    expect(find.text('Dr. Chipo Ncube'), findsOneWidget);
  });

  testWidgets('voice input fills chat transcript in demo', (tester) async {
    final session = AuthSession();
    await session.signIn(accessToken: 't', displayName: 'Tendai');

    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<AiAssistantRepository>.value(value: DemoAiAssistantRepository()),
          Provider<VoiceInputService Function()>.value(value: DemoVoiceInputService.new),
        ],
        child: const MaterialApp(home: AiAssistantPage()),
      ),
    );

    await tester.pumpAndSettle();
    await tester.tap(find.byTooltip('Voice input'));
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 1300));
    await tester.pumpAndSettle();

    expect(find.textContaining('fever'), findsWidgets);
    expect(find.text('Voice input ready'), findsOneWidget);
  });

  testWidgets('specialty hub lists wellness maternal pediatric mood second opinion', (tester) async {
    await tester.pumpWidget(
      const MaterialApp(home: SpecialtyHubPage()),
    );
    expect(find.text('Wellness & care plans'), findsOneWidget);
    expect(find.text('Maternal health'), findsOneWidget);
    expect(find.text('Pediatric care'), findsOneWidget);
    expect(find.text('Mental health'), findsOneWidget);
    expect(find.text('Second opinion'), findsOneWidget);
  });

  testWidgets('wellness page shows goals and care plan tasks', (tester) async {
    final session = AuthSession();
    await session.signIn(accessToken: 't', displayName: 'Tendai');
    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<SpecialtyCareRepository>.value(value: DemoSpecialtyCareRepository()),
        ],
        child: const MaterialApp(home: WellnessPage()),
      ),
    );
    await tester.pumpAndSettle();
    expect(find.text('Health goals'), findsOneWidget);
    expect(find.textContaining('Hypertension'), findsOneWidget);
    expect(find.text('Take evening medication'), findsOneWidget);
  });

  testWidgets('mood tracking prompts therapy after three rating-1 logs', (tester) async {
    final session = AuthSession();
    await session.signIn(accessToken: 't', displayName: 'Tendai');
    final repo = DemoSpecialtyCareRepository();
    await repo.createMoodLog(rating: 1);
    await repo.createMoodLog(rating: 1);

    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<SpecialtyCareRepository>.value(value: repo),
        ],
        child: const MaterialApp(home: MoodTrackingPage()),
      ),
    );
    await tester.pumpAndSettle();

    await tester.tap(find.text('1'));
    await tester.pump();
    await tester.tap(find.text('Save mood log'));
    await tester.pumpAndSettle();

    expect(find.text('Mental health resources'), findsOneWidget);
    expect(find.text('Find a therapist'), findsOneWidget);
  });

  testWidgets('app boots', (tester) async {
    final session = AuthSession();
    await tester.pumpWidget(HealthPlatformApp(session: session));
    await tester.pump();
    expect(find.text('Health Platform'), findsOneWidget);
  });
}
