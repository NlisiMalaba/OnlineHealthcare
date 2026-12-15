import { toDateInputValue } from "@/lib/format";
import type {
  AdminAccount,
  AdminAccountList,
  AdminDashboardMetrics,
  PendingLicenseVerificationList,
  PlatformConfiguration,
} from "@/lib/types/admin-dashboard";

type AdminDemoState = {
  accounts: AdminAccount[];
  licenses: PendingLicenseVerificationList["items"];
  config: PlatformConfiguration;
};

function createInitialState(): AdminDemoState {
  const now = Date.now();
  return {
    accounts: [
      {
        accountType: "Doctor",
        accountId: "d-1",
        userId: "u-d1",
        displayName: "Dr. Tendai Moyo",
        email: "tendai.doctor@example.com",
        phoneNumber: "+263771000001",
        status: "active",
        rejectionReason: null,
        isDeactivated: false,
        createdAtUtc: new Date(now - 90 * 86_400_000).toISOString(),
        updatedAtUtc: new Date(now - 2 * 86_400_000).toISOString(),
      },
      {
        accountType: "Doctor",
        accountId: "d-2",
        userId: "u-d2",
        displayName: "Dr. Rudo Ncube",
        email: "rudo.doctor@example.com",
        phoneNumber: "+263771000002",
        status: "pending",
        rejectionReason: null,
        isDeactivated: false,
        createdAtUtc: new Date(now - 3 * 86_400_000).toISOString(),
        updatedAtUtc: new Date(now - 3 * 86_400_000).toISOString(),
      },
    ],
    licenses: [
      {
        queueItemId: "q-1",
        doctorId: "d-2",
        userId: "u-d2",
        fullName: "Dr. Rudo Ncube",
        licenseNumber: "MD-ZW-88421",
        specialty: "General Practice",
        yearsOfExperience: 8,
        email: "rudo.doctor@example.com",
        phoneNumber: "+263771000002",
        clinicAddress: "14 Jason Moyo Ave, Harare",
        credentialsStorageKey: "credentials/d-2.pdf",
        verificationStatus: "pending",
        queuedAtUtc: new Date(now - 2 * 86_400_000).toISOString(),
        doctorRegisteredAtUtc: new Date(now - 3 * 86_400_000).toISOString(),
      },
      {
        queueItemId: "q-2",
        doctorId: "d-3",
        userId: "u-d3",
        fullName: "Dr. Farai Dube",
        licenseNumber: "MD-ZW-99102",
        specialty: "Pediatrics",
        yearsOfExperience: 12,
        email: "farai.doctor@example.com",
        phoneNumber: "+263771000003",
        clinicAddress: "22 Enterprise Rd, Harare",
        credentialsStorageKey: null,
        verificationStatus: "pending",
        queuedAtUtc: new Date(now - 86_400_000).toISOString(),
        doctorRegisteredAtUtc: new Date(now - 86_400_000).toISOString(),
      },
    ],
    config: {
      creditBalanceWarningThresholdPercent: 80,
      creditDefaultRepaymentDueDays: 30,
      instalmentMinimumExpenseMinorUnits: 5000,
      instalmentLateFeeMinorUnits: 250,
      instalmentMaxInstalments: 6,
      instalmentReminderLeadHours: 24,
      instalmentMissedPaymentGraceHours: 48,
      earlyCancellationWindowHours: 2,
      defaultLateCancellationRetentionPercent: 25,
      prohibitedContentTerms: ["scam", "hate speech", "illegal drugs"],
      updatedByAdminUserId: "admin-1",
      updatedAtUtc: new Date(now - 7 * 86_400_000).toISOString(),
    },
  };
}

let state: AdminDemoState | null = null;

function demo(): AdminDemoState {
  if (!state) state = createInitialState();
  return state;
}

export function getDemoAdminMetrics(date?: string): AdminDashboardMetrics {
  return {
    metricsDate: date ?? toDateInputValue(new Date()),
    totalPatients: 1842,
    totalDoctors: 126,
    dailyActiveUsers: 312,
    completedTransactionCount: 94,
    transactionVolumes: [
      {
        currency: "USD",
        totalAmountMinorUnits: 482_500,
        completedTransactionCount: 71,
      },
      {
        currency: "ZWG",
        totalAmountMinorUnits: 1_250_000,
        completedTransactionCount: 23,
      },
    ],
  };
}

export function getDemoAdminAccounts(filters?: {
  accountType?: string;
  status?: string;
  includeDeactivated?: boolean;
}): AdminAccountList {
  let items = [...demo().accounts];
  if (!filters?.includeDeactivated) {
    items = items.filter((a) => !a.isDeactivated);
  }
  if (filters?.accountType) {
    const route = filters.accountType.toLowerCase();
    items = items.filter((a) => a.accountType.toLowerCase() === route);
  }
  if (filters?.status) {
    items = items.filter(
      (a) => a.status.toLowerCase() === filters.status!.toLowerCase(),
    );
  }
  return { items, page: 1, pageSize: 50, totalCount: items.length };
}

export function demoApproveAccount(accountType: string, accountId: string): AdminAccount {
  const account = findAccount(accountType, accountId);
  account.status = "active";
  account.isDeactivated = false;
  account.updatedAtUtc = new Date().toISOString();
  return { ...account };
}

export function demoSuspendAccount(accountType: string, accountId: string): AdminAccount {
  const account = findAccount(accountType, accountId);
  account.status = "suspended";
  account.updatedAtUtc = new Date().toISOString();
  return { ...account };
}

export function demoDeactivateAccount(accountType: string, accountId: string): AdminAccount {
  const account = findAccount(accountType, accountId);
  account.status = "deactivated";
  account.isDeactivated = true;
  account.updatedAtUtc = new Date().toISOString();
  return { ...account };
}

function findAccount(accountType: string, accountId: string): AdminAccount {
  const account = demo().accounts.find((a) => a.accountId === accountId);
  if (!account) throw new Error("Account not found.");
  void accountType;
  return account;
}

export function getDemoPendingLicenses(): PendingLicenseVerificationList {
  const items = [...demo().licenses];
  return { items, page: 1, pageSize: 50, totalCount: items.length };
}

export function demoVerifyLicense(doctorId: string) {
  demo().licenses = demo().licenses.filter((l) => l.doctorId !== doctorId);
  const account = demo().accounts.find((a) => a.accountId === doctorId);
  if (account) {
    account.status = "active";
    account.updatedAtUtc = new Date().toISOString();
  }
  return {
    doctorId,
    verificationStatus: "verified",
    rejectionReason: null,
    updatedAtUtc: new Date().toISOString(),
  };
}

export function demoRejectLicense(doctorId: string, reason: string) {
  demo().licenses = demo().licenses.filter((l) => l.doctorId !== doctorId);
  const account = demo().accounts.find((a) => a.accountId === doctorId);
  if (account) {
    account.status = "rejected";
    account.rejectionReason = reason;
    account.updatedAtUtc = new Date().toISOString();
  }
  return {
    doctorId,
    verificationStatus: "rejected",
    rejectionReason: reason,
    updatedAtUtc: new Date().toISOString(),
  };
}

export function getDemoPlatformConfig(): PlatformConfiguration {
  return { ...demo().config, prohibitedContentTerms: [...demo().config.prohibitedContentTerms] };
}

export function demoUpdatePlatformConfig(
  patch: Omit<PlatformConfiguration, "updatedByAdminUserId" | "updatedAtUtc">,
): PlatformConfiguration {
  demo().config = {
    ...patch,
    updatedByAdminUserId: "admin-demo",
    updatedAtUtc: new Date().toISOString(),
  };
  return getDemoPlatformConfig();
}

export function createDemoAdminCsv(
  reportType: string,
  from: string,
  to: string,
): Blob {
  const header = "dimension,value,reportType,from,to\n";
  const rows = [
    `Harare,120,${reportType},${from},${to}`,
    `Bulawayo,64,${reportType},${from},${to}`,
    `Mutare,28,${reportType},${from},${to}`,
  ].join("\n");
  return new Blob([header + rows + "\n"], { type: "text/csv" });
}
