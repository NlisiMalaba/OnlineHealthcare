using HealthPlatform.Application.Security;

namespace HealthPlatform.Application.Notifications;

public static class NotificationPreferenceCatalog
{
  private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> EventTypesByRole =
      new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase)
      {
          [ApplicationRoles.Patient] =
          [
              NotificationEventTypes.AppointmentConfirmed,
              NotificationEventTypes.AppointmentReminder,
              NotificationEventTypes.AppointmentRescheduled,
              NotificationEventTypes.QueuePositionTwoReached,
              NotificationEventTypes.QueueMarkedAbsent,
              NotificationEventTypes.QueueDelayRecalculated,
              NotificationEventTypes.PrescriptionIssued,
              NotificationEventTypes.PrescriptionCancelled,
              NotificationEventTypes.MedicationDoseReminder,
              NotificationEventTypes.MedicationScheduleCompleted,
              NotificationEventTypes.OrderStatusChanged,
              NotificationEventTypes.PaymentFailed,
              NotificationEventTypes.CreditBalanceWarning,
              NotificationEventTypes.CreditLimitChanged,
              NotificationEventTypes.CreditRepaymentReminder,
              NotificationEventTypes.InstalmentDueReminder,
              NotificationEventTypes.InstalmentMissedPayment,
              NotificationEventTypes.AccountLocked,
              NotificationEventTypes.ConsecutiveLowMoodPrompt,
              NotificationEventTypes.AntenatalRecordCreated,
              NotificationEventTypes.AntenatalCheckupReminder,
              NotificationEventTypes.FetalMonitoringReminder,
              NotificationEventTypes.VaccinationDueReminder,
              NotificationEventTypes.ChildGrowthOutOfRangeAlert,
              NotificationEventTypes.DisputeClosed
          ],
          [ApplicationRoles.Doctor] =
          [
              NotificationEventTypes.AppointmentConfirmed,
              NotificationEventTypes.AppointmentReminder,
              NotificationEventTypes.AppointmentRescheduled,
              NotificationEventTypes.DrugInteractionAlert,
              NotificationEventTypes.MedicationScheduleCompleted,
              NotificationEventTypes.DoctorLicenseVerified,
              NotificationEventTypes.DoctorLicenseRejected,
              NotificationEventTypes.AccountLocked,
              NotificationEventTypes.AntenatalRecordCreated,
              NotificationEventTypes.AntenatalCheckupReminder,
              NotificationEventTypes.BirthPlanUpdated,
              NotificationEventTypes.DisputeClosed
          ],
          [ApplicationRoles.Pharmacy] =
          [
              NotificationEventTypes.OrderReceived,
              NotificationEventTypes.LowStockAlert,
              NotificationEventTypes.AccountLocked,
              NotificationEventTypes.DisputeClosed
          ]
      };

    public static IReadOnlyList<string> GetConfigurableEventTypes(IReadOnlyList<string> roles)
    {
        var eventTypes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var role in roles)
        {
            if (EventTypesByRole.TryGetValue(role, out var roleEventTypes))
            {
                foreach (var eventType in roleEventTypes)
                {
                    eventTypes.Add(eventType);
                }
            }
        }

        return eventTypes.OrderBy(eventType => eventType, StringComparer.Ordinal).ToList();
    }

    public static bool IsConfigurableForRoles(string eventType, IReadOnlyList<string> roles) =>
        GetConfigurableEventTypes(roles).Contains(eventType, StringComparer.Ordinal);
}
