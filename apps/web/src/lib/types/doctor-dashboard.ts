export type DoctorUpcomingAppointment = {
  appointmentId: string;
  patientId: string;
  patientName: string;
  scheduledAtUtc: string;
  consultationType: string;
  status: string;
};

export type DoctorRecentConsultation = {
  appointmentId: string;
  patientId: string;
  patientName: string;
  completedAtUtc: string;
  consultationType: string;
};

export type DoctorPendingPrescription = {
  prescriptionId: string;
  patientId: string;
  patientName: string;
  medicationName: string;
  dosage: string;
  frequency: string;
  issuedAtUtc: string;
  expiresAtUtc: string;
};

export type DoctorActivePrescriptionSummary = {
  prescriptionId: string;
  medicationName: string;
  expiresAtUtc: string;
};

export type DoctorPatientListItem = {
  patientId: string;
  patientName: string;
  lastConsultationAtUtc: string | null;
  activePrescriptions: DoctorActivePrescriptionSummary[];
};

export type DoctorDashboard = {
  upcomingAppointments: DoctorUpcomingAppointment[];
  recentConsultations: DoctorRecentConsultation[];
  pendingPrescriptions: DoctorPendingPrescription[];
  patients: DoctorPatientListItem[];
  generatedAtUtc: string;
  freshUntilUtc: string;
};

export type DoctorCurrencyEarnings = {
  currency: string;
  totalAmountMinorUnits: number;
  completedPaymentCount: number;
};

export type DoctorPeriodEarnings = {
  periodDate: string;
  currency: string;
  totalAmountMinorUnits: number;
  completedPaymentCount: number;
};

export type DoctorConsultationTypeEarnings = {
  consultationType: string;
  currency: string;
  totalAmountMinorUnits: number;
  completedPaymentCount: number;
};

export type DoctorRevenueAnalytics = {
  from: string;
  to: string;
  totalEarnings: DoctorCurrencyEarnings[];
  earningsByPeriod: DoctorPeriodEarnings[];
  earningsByConsultationType: DoctorConsultationTypeEarnings[];
};

export type DoctorNewPatientsByPeriod = {
  periodDate: string;
  newPatientCount: number;
};

export type DoctorConsultationFrequency = {
  periodDate: string;
  consultationCount: number;
};

export type DoctorPatientAnalytics = {
  from: string;
  to: string;
  totalActivePatients: number;
  newPatientsByPeriod: DoctorNewPatientsByPeriod[];
  consultationFrequency: DoctorConsultationFrequency[];
};

export type DoctorAnalyticsReportType =
  | "revenue"
  | "revenueByConsultationType"
  | "newPatients"
  | "consultationFrequency";

export type DateRange = {
  from: string;
  to: string;
};
