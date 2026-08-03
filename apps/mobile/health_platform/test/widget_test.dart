import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:provider/provider.dart';
import 'package:shared_preferences/shared_preferences.dart';

import 'package:health_platform/core/session/auth_session.dart';
import 'package:health_platform/data/demo_doctor_repository.dart';
import 'package:health_platform/data/demo_patient_repository.dart';
import 'package:health_platform/data/doctor_repository.dart';
import 'package:health_platform/data/patient_repository.dart';
import 'package:health_platform/features/auth/login_page.dart';
import 'package:health_platform/features/emergency/emergency_api_client.dart';
import 'package:health_platform/features/home/doctor_shell.dart';
import 'package:health_platform/features/home/patient_shell.dart';
import 'package:health_platform/main.dart';

void main() {
  setUpAll(() {
    SharedPreferences.setMockInitialValues({});
    GoogleFonts.config.allowRuntimeFetching = false;
  });

  testWidgets('login page shows sign in controls', (tester) async {
    final session = AuthSession();
    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<PatientRepository>.value(value: DemoPatientRepository(session: session)),
          Provider<DoctorRepository>.value(value: DemoDoctorRepository(session: session)),
        ],
        child: const MaterialApp(home: LoginPage()),
      ),
    );

    expect(find.text('Health Platform'), findsOneWidget);
    expect(find.text('Sign in'), findsOneWidget);
    expect(find.text('Doctor'), findsOneWidget);
  });

  testWidgets('demo login opens patient shell with SOS', (tester) async {
    final session = AuthSession();
    final repo = DemoPatientRepository(session: session);

    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<PatientRepository>.value(value: repo),
          Provider<DoctorRepository>.value(value: DemoDoctorRepository(session: session)),
          Provider<EmergencyApiClient>.value(value: StubEmergencyApiClient()),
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
      ),
    );

    await tester.tap(find.text('Sign in'));
    await tester.pumpAndSettle();

    expect(find.textContaining('Hello,'), findsOneWidget);

    await tester.tap(find.text('SOS'));
    await tester.pumpAndSettle();
    expect(find.text('Hold for emergency help'), findsOneWidget);
  });

  testWidgets('doctor demo login opens appointments workspace', (tester) async {
    final session = AuthSession();

    await tester.pumpWidget(
      MultiProvider(
        providers: [
          ChangeNotifierProvider.value(value: session),
          Provider<PatientRepository>.value(value: DemoPatientRepository(session: session)),
          Provider<DoctorRepository>.value(value: DemoDoctorRepository(session: session)),
          Provider<EmergencyApiClient>.value(value: StubEmergencyApiClient()),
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
      ),
    );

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

  testWidgets('app boots', (tester) async {
    final session = AuthSession();
    await tester.pumpWidget(HealthPlatformApp(session: session));
    await tester.pump();
    expect(find.text('Health Platform'), findsOneWidget);
  });
}
