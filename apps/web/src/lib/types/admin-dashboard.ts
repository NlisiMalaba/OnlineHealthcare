export type AdminAccountType = "Doctor" | "Pharmacy" | "LabPartner";

export type AdminTransactionVolume = {
  currency: string;
  totalAmountMinorUnits: number;
  completedTransactionCount: number;
};

export type AdminDashboardMetrics = {
  metricsDate: string;
  totalPatients: number;
  totalDoctors: number;
  totalPharmacies: number;
  totalLabPartners: number;
  dailyActiveUsers: number;
  completedTransactionCount: number;
  transactionVolumes: AdminTransactionVolume[];
};

export type AdminAccount = {
  accountType: AdminAccountType | string;
  accountId: string;
  userId: string;
  displayName: string;
  email: string;
  phoneNumber: string;
  status: string;
  rejectionReason: string | null;
  isDeactivated: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
};

export type AdminAccountList = {
  items: AdminAccount[];
  page: number;
  pageSize: number;
  totalCount: number;
};

export type PendingLicenseVerification = {
  queueItemId: string;
  doctorId: string;
  userId: string;
  fullName: string;
  licenseNumber: string;
  specialty: string;
  yearsOfExperience: number;
  email: string;
  phoneNumber: string;
  clinicAddress: string;
  credentialsStorageKey: string | null;
  verificationStatus: string;
  queuedAtUtc: string;
  doctorRegisteredAtUtc: string;
};

export type PendingLicenseVerificationList = {
  items: PendingLicenseVerification[];
  page: number;
  pageSize: number;
  totalCount: number;
};

export type LicenseVerificationResult = {
  doctorId: string;
  verificationStatus: string;
  rejectionReason: string | null;
  updatedAtUtc: string;
};

export type Dispute = {
  disputeId: string;
  reporterUserId: string;
  reporterPartyType: string;
  respondentUserId: string;
  respondentPartyType: string;
  subject: string;
  description: string;
  resolutionNotes: string | null;
  status: string;
  closedAtUtc: string | null;
  closedByAdminUserId: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
};

export type DisputeList = {
  items: Dispute[];
  page: number;
  pageSize: number;
  totalCount: number;
};

export type PlatformConfiguration = {
  creditBalanceWarningThresholdPercent: number;
  creditDefaultRepaymentDueDays: number;
  instalmentMinimumExpenseMinorUnits: number;
  instalmentLateFeeMinorUnits: number;
  instalmentMaxInstalments: number;
  instalmentReminderLeadHours: number;
  instalmentMissedPaymentGraceHours: number;
  earlyCancellationWindowHours: number;
  defaultLateCancellationRetentionPercent: number;
  prohibitedContentTerms: string[];
  updatedByAdminUserId: string | null;
  updatedAtUtc: string;
};

export type AdminAnalyticsReportType =
  | "consultationVolumes"
  | "revenue"
  | "userGrowth"
  | "geographicDistribution";

export function accountTypeToRoute(accountType: string): string {
  switch (accountType.toLowerCase()) {
    case "doctor":
    case "doctors":
      return "doctor";
    case "pharmacy":
    case "pharmacies":
      return "pharmacy";
    case "labpartner":
    case "lab_partner":
    case "lab-partner":
    case "lab-partners":
      return "lab-partner";
    default:
      return accountType.toLowerCase();
  }
}
