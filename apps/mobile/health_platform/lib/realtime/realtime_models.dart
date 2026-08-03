class QueuePositionUpdate {
  const QueuePositionUpdate({
    required this.queueEntryId,
    required this.appointmentId,
    required this.queuePosition,
    required this.estimatedWaitMinutes,
    required this.updatedAtUtc,
  });

  final String queueEntryId;
  final String appointmentId;
  final int queuePosition;
  final int estimatedWaitMinutes;
  final DateTime updatedAtUtc;
}

class SessionDurationTick {
  const SessionDurationTick({
    required this.appointmentId,
    required this.durationSeconds,
    required this.tickAtUtc,
  });

  final String appointmentId;
  final int durationSeconds;
  final DateTime tickAtUtc;

  String get formatted {
    final minutes = durationSeconds ~/ 60;
    final seconds = durationSeconds % 60;
    return '${minutes.toString().padLeft(2, '0')}:${seconds.toString().padLeft(2, '0')}';
  }
}

class SessionChatMessage {
  const SessionChatMessage({
    required this.appointmentId,
    required this.messageId,
    required this.senderRole,
    required this.sentAtUtc,
    required this.message,
    this.isLocal = false,
  });

  final String appointmentId;
  final String messageId;
  final String senderRole;
  final DateTime sentAtUtc;
  final String message;
  final bool isLocal;
}

class InAppNotification {
  const InAppNotification({
    required this.notificationId,
    required this.eventType,
    required this.title,
    required this.body,
    required this.criticality,
    required this.deliveredAtUtc,
    this.data = const {},
  });

  final String notificationId;
  final String eventType;
  final String title;
  final String body;
  final String criticality;
  final DateTime deliveredAtUtc;
  final Map<String, String> data;
}

class PatientQueueEntry {
  const PatientQueueEntry({
    required this.id,
    required this.appointmentId,
    required this.patientId,
    required this.doctorId,
    required this.patientName,
    required this.appointmentScheduledAtUtc,
    required this.queuePosition,
    required this.estimatedWaitMinutes,
    required this.arrivalStatus,
    required this.joinedAtUtc,
  });

  final String id;
  final String appointmentId;
  final String patientId;
  final String doctorId;
  final String patientName;
  final DateTime appointmentScheduledAtUtc;
  final int queuePosition;
  final int estimatedWaitMinutes;
  final String arrivalStatus;
  final DateTime joinedAtUtc;
}
