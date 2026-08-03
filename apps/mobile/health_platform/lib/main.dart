import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:provider/provider.dart';

import 'core/app_config.dart';
import 'core/session/auth_session.dart';
import 'data/ai_assistant_repository.dart';
import 'data/demo_ai_assistant_repository.dart';
import 'data/demo_doctor_repository.dart';
import 'data/demo_patient_repository.dart';
import 'data/doctor_repository.dart';
import 'data/http_ai_assistant_repository.dart';
import 'data/http_doctor_repository.dart';
import 'data/http_patient_repository.dart';
import 'data/patient_repository.dart';
import 'data/demo_specialty_care_repository.dart';
import 'data/http_specialty_care_repository.dart';
import 'data/specialty_care_repository.dart';
import 'features/ai_assistant/voice_input_service.dart';
import 'features/auth/login_page.dart';
import 'features/emergency/emergency_api_client.dart';
import 'features/home/doctor_shell.dart';
import 'features/home/patient_shell.dart';
import 'realtime/notification_inbox.dart';
import 'realtime/notification_realtime_client.dart';
import 'realtime/queue_realtime_client.dart';
import 'realtime/telemedicine_realtime_client.dart';

Future<void> main() async {
  WidgetsFlutterBinding.ensureInitialized();
  final session = AuthSession();
  await session.restore();
  runApp(HealthPlatformApp(session: session));
}

class HealthPlatformApp extends StatelessWidget {
  const HealthPlatformApp({super.key, required this.session});

  final AuthSession session;

  @override
  Widget build(BuildContext context) {
    final patientRepository = AppConfig.useDemoData
        ? DemoPatientRepository(session: session)
        : HttpPatientRepository(session: session);
    final doctorRepository = AppConfig.useDemoData
        ? DemoDoctorRepository(session: session)
        : HttpDoctorRepository(session: session);
    final aiAssistantRepository = AppConfig.useDemoData
        ? DemoAiAssistantRepository()
        : HttpAiAssistantRepository(session: session);
    final specialtyCareRepository = AppConfig.useDemoData
        ? DemoSpecialtyCareRepository()
        : HttpSpecialtyCareRepository(session: session);

    final notificationClient = AppConfig.useDemoData
        ? DemoNotificationRealtimeClient()
        : SignalRNotificationRealtimeClient(session: session);
    final inbox = NotificationInbox(client: notificationClient);

    return MultiProvider(
      providers: [
        ChangeNotifierProvider<AuthSession>.value(value: session),
        Provider<PatientRepository>.value(value: patientRepository),
        Provider<DoctorRepository>.value(value: doctorRepository),
        Provider<AiAssistantRepository>.value(value: aiAssistantRepository),
        Provider<SpecialtyCareRepository>.value(value: specialtyCareRepository),
        Provider<VoiceInputService Function()>.value(
          value: DemoVoiceInputService.new,
        ),
        Provider<EmergencyApiClient>.value(
          value: patientRepository is DemoPatientRepository
              ? StubEmergencyApiClient()
              : HttpEmergencyApiClient(session: session),
        ),
        Provider<TelemedicineRealtimeClient Function()>.value(
          value: () => AppConfig.useDemoData
              ? DemoTelemedicineRealtimeClient()
              : SignalRTelemedicineRealtimeClient(session: session),
        ),
        Provider<QueueRealtimeClient Function()>.value(
          value: () => AppConfig.useDemoData
              ? DemoQueueRealtimeClient()
              : SignalRQueueRealtimeClient(session: session),
        ),
        ChangeNotifierProvider<NotificationInbox>.value(value: inbox),
      ],
      child: MaterialApp(
        title: 'Health Platform',
        debugShowCheckedModeBanner: false,
        theme: _buildTheme(),
        home: Consumer<AuthSession>(
          builder: (context, auth, _) {
            if (!auth.isAuthenticated) {
              return const LoginPage();
            }
            WidgetsBinding.instance.addPostFrameCallback((_) {
              context.read<NotificationInbox>().start();
            });
            return auth.role == AppRole.doctor
                ? const DoctorShell()
                : const PatientShell();
          },
        ),
      ),
    );
  }

  ThemeData _buildTheme() {
    const seed = Color(0xFF0B6E4F);
    final base = ColorScheme.fromSeed(
      seedColor: seed,
      brightness: Brightness.light,
    );
    final textTheme = GoogleFonts.dmSansTextTheme();
    return ThemeData(
      colorScheme: base.copyWith(
        primary: seed,
        secondary: const Color(0xFF1B9AAA),
        surface: const Color(0xFFF4F7F5),
      ),
      textTheme: textTheme,
      scaffoldBackgroundColor: const Color(0xFFF4F7F5),
      appBarTheme: AppBarTheme(
        backgroundColor: seed,
        foregroundColor: Colors.white,
        elevation: 0,
        titleTextStyle: GoogleFonts.dmSans(
          fontSize: 18,
          fontWeight: FontWeight.w600,
          color: Colors.white,
        ),
      ),
      inputDecorationTheme: InputDecorationTheme(
        filled: true,
        fillColor: Colors.white,
        border: OutlineInputBorder(borderRadius: BorderRadius.circular(12)),
      ),
      filledButtonTheme: FilledButtonThemeData(
        style: FilledButton.styleFrom(
          minimumSize: const Size.fromHeight(48),
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
        ),
      ),
      useMaterial3: true,
    );
  }
}
