namespace HealthPlatform.Application.Notifications;

public static class NotificationEventTypes
{
    public const string AppointmentConfirmed = "appointment.confirmed";
    public const string AppointmentReminder = "appointment.reminder";
    public const string AppointmentRescheduled = "appointment.rescheduled";
    public const string QueuePositionTwoReached = "queue.position_two_reached";
    public const string QueueMarkedAbsent = "queue.marked_absent";
    public const string QueueDelayRecalculated = "queue.delay_recalculated";
    public const string PrescriptionIssued = "prescription.issued";
    public const string PrescriptionCancelled = "prescription.cancelled";
    public const string DrugInteractionAlert = "prescription.drug_interaction_alert";
    public const string MedicationDoseReminder = "wellness.medication_dose_reminder";
    public const string MedicationScheduleCompleted = "wellness.medication_schedule_completed";
    public const string ConsecutiveMissedDoses = "wellness.consecutive_missed_doses";
    public const string OrderStatusChanged = "pharmacy.order_status_changed";
    public const string OrderPlaced = "pharmacy.order_placed";
    public const string OrderReceived = "pharmacy.order_received";
    public const string LowStockAlert = "pharmacy.low_stock_alert";
    public const string PaymentFailed = "payment.failed";
    public const string CreditBalanceWarning = "payment.credit_balance_warning";
    public const string CreditLimitChanged = "payment.credit_limit_changed";
    public const string CreditRepaymentReminder = "payment.credit_repayment_reminder";
    public const string InstalmentDueReminder = "payment.instalment_due_reminder";
    public const string InstalmentMissedPayment = "payment.instalment_missed_payment";
    public const string AccountLocked = "identity.account_locked";
    public const string DoctorLicenseVerified = "identity.doctor_license_verified";
    public const string DoctorLicenseRejected = "identity.doctor_license_rejected";
    public const string NextOfKinDesignated = "next_of_kin.designated";
    public const string EmergencyAlert = "next_of_kin.emergency_alert";
    public const string LabResultUploaded = "labs.result_uploaded";
    public const string CriticalLabResultAlert = "labs.critical_result_alert";
    public const string ConsecutiveLowMoodPrompt = "mental_health.consecutive_low_mood_prompt";
    public const string AntenatalRecordCreated = "maternal.antenatal_record_created";
    public const string AntenatalCheckupReminder = "maternal.antenatal_checkup_reminder";
    public const string FetalMonitoringReminder = "maternal.fetal_monitoring_reminder";
    public const string BirthPlanUpdated = "maternal.birth_plan_updated";
    public const string VaccinationDueReminder = "wellness.vaccination_due_reminder";
    public const string ChildGrowthOutOfRangeAlert = "maternal.child_growth_out_of_range_alert";
    public const string CarePlanTaskDueReminder = "wellness.care_plan_task_due_reminder";
    public const string CarePlanReviewReminder = "wellness.care_plan_review_reminder";
    public const string AppointmentRatingPrompt = "ratings.appointment_rating_prompt";
    public const string DisputeClosed = "admin.dispute_closed";
}
