import 'package:flutter/material.dart';

import 'features/emergency/sos_home_page.dart';

void main() {
  runApp(const HealthPlatformApp());
}

class HealthPlatformApp extends StatelessWidget {
  const HealthPlatformApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Health Platform',
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(
          seedColor: const Color(0xFF0B6E4F),
          brightness: Brightness.light,
        ),
        useMaterial3: true,
      ),
      home: const SosHomePage(),
    );
  }
}
