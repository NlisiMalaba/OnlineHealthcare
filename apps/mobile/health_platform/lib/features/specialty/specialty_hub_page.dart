import 'package:flutter/material.dart';

import '../maternal/maternal_page.dart';
import '../mental_health/mood_tracking_page.dart';
import '../pediatric/pediatric_page.dart';
import '../second_opinion/second_opinion_page.dart';
import '../wellness/wellness_page.dart';

class SpecialtyHubPage extends StatelessWidget {
  const SpecialtyHubPage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Specialty care')),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Text(
            'Wellness, maternal, pediatric, mental health, and second opinions',
            style: Theme.of(context).textTheme.bodyLarge,
          ),
          const SizedBox(height: 16),
          _Tile(
            icon: Icons.favorite_outline,
            title: 'Wellness & care plans',
            subtitle: 'Goals, metrics, and chronic care tasks',
            onTap: () => Navigator.of(context).push(
              MaterialPageRoute(builder: (_) => const WellnessPage()),
            ),
          ),
          _Tile(
            icon: Icons.pregnant_woman_outlined,
            title: 'Maternal health',
            subtitle: 'Antenatal record and birth plan',
            onTap: () => Navigator.of(context).push(
              MaterialPageRoute(builder: (_) => const MaternalPage()),
            ),
          ),
          _Tile(
            icon: Icons.child_care_outlined,
            title: 'Pediatric care',
            subtitle: 'Child profiles, growth, vaccinations',
            onTap: () => Navigator.of(context).push(
              MaterialPageRoute(builder: (_) => const PediatricPage()),
            ),
          ),
          _Tile(
            icon: Icons.psychology_outlined,
            title: 'Mental health',
            subtitle: 'Mood tracking and crisis support',
            onTap: () => Navigator.of(context).push(
              MaterialPageRoute(builder: (_) => const MoodTrackingPage()),
            ),
          ),
          _Tile(
            icon: Icons.diversity_3_outlined,
            title: 'Second opinion',
            subtitle: 'Share selected record sections with another doctor',
            onTap: () => Navigator.of(context).push(
              MaterialPageRoute(builder: (_) => const SecondOpinionPage()),
            ),
          ),
        ],
      ),
    );
  }
}

class _Tile extends StatelessWidget {
  const _Tile({
    required this.icon,
    required this.title,
    required this.subtitle,
    required this.onTap,
  });

  final IconData icon;
  final String title;
  final String subtitle;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 10),
      child: Material(
        color: Colors.white,
        borderRadius: BorderRadius.circular(14),
        child: ListTile(
          leading: Icon(icon, color: Theme.of(context).colorScheme.primary),
          title: Text(title),
          subtitle: Text(subtitle),
          trailing: const Icon(Icons.chevron_right),
          onTap: onTap,
        ),
      ),
    );
  }
}
