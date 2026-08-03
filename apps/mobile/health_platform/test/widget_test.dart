import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:health_platform/features/emergency/emergency_api_client.dart';
import 'package:health_platform/features/emergency/sos_home_page.dart';
import 'package:health_platform/main.dart';

void main() {
  testWidgets('SOS home shows emergency button', (WidgetTester tester) async {
    final client = StubEmergencyApiClient();

    await tester.pumpWidget(
      MaterialApp(
        home: SosHomePage(apiClient: client),
      ),
    );

    expect(find.text('SOS'), findsOneWidget);
    expect(find.text('Hold for emergency help'), findsOneWidget);

    await tester.tap(find.text('SOS'));
    await tester.pumpAndSettle();

    expect(client.lastAlertId, isNotNull);
    expect(find.textContaining('without GPS'), findsOneWidget);
  });

  testWidgets('app boots to emergency scaffold', (WidgetTester tester) async {
    await tester.pumpWidget(const HealthPlatformApp());
    expect(find.text('SOS'), findsOneWidget);
  });
}
