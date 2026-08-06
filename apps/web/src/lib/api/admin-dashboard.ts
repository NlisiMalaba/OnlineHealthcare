import { AppConfig } from "@/lib/config";
import { apiBlob, apiJson, ensureAuthenticated } from "@/lib/api/client";
import {
  createDemoAdminCsv,
  demoAddDisputeNotes,
  demoApproveAccount,
  demoCloseDispute,
  demoDeactivateAccount,
  demoRejectLicense,
  demoSuspendAccount,
  demoUpdatePlatformConfig,
  demoVerifyLicense,
  getDemoAdminAccounts,
  getDemoAdminMetrics,
  getDemoDisputes,
  getDemoPendingLicenses,
  getDemoPlatformConfig,
} from "@/lib/api/admin-demo";
import type {
  AdminAccount,
  AdminAccountList,
  AdminAnalyticsReportType,
  AdminDashboardMetrics,
  Dispute,
  DisputeList,
  LicenseVerificationResult,
  PendingLicenseVerificationList,
  PlatformConfiguration,
} from "@/lib/types/admin-dashboard";

function delay(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

export async function getAdminDashboardMetrics(
  accessToken: string | null,
  date?: string,
): Promise<AdminDashboardMetrics> {
  if (AppConfig.useDemoData) {
    await delay(180);
    return getDemoAdminMetrics(date);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<AdminDashboardMetrics>("/api/v1/admin/dashboard", {
    accessToken: token,
    query: { date },
  });
}

export async function listAdminAccounts(
  accessToken: string | null,
  query?: {
    accountType?: string;
    status?: string;
    includeDeactivated?: boolean;
    page?: number;
    pageSize?: number;
  },
): Promise<AdminAccountList> {
  if (AppConfig.useDemoData) {
    await delay(180);
    return getDemoAdminAccounts(query);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<AdminAccountList>("/api/v1/admin/accounts", {
    accessToken: token,
    query: {
      accountType: query?.accountType,
      status: query?.status,
      includeDeactivated: query?.includeDeactivated ? "true" : undefined,
      page: query?.page != null ? String(query.page) : undefined,
      pageSize: query?.pageSize != null ? String(query.pageSize) : undefined,
    },
  });
}

export async function approveAdminAccount(
  accessToken: string | null,
  accountTypeRoute: string,
  accountId: string,
): Promise<AdminAccount> {
  if (AppConfig.useDemoData) {
    await delay(200);
    return demoApproveAccount(accountTypeRoute, accountId);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<AdminAccount>(
    `/api/v1/admin/accounts/${accountTypeRoute}/${accountId}/approve`,
    { method: "POST", accessToken: token, body: {} },
  );
}

export async function suspendAdminAccount(
  accessToken: string | null,
  accountTypeRoute: string,
  accountId: string,
): Promise<AdminAccount> {
  if (AppConfig.useDemoData) {
    await delay(200);
    return demoSuspendAccount(accountTypeRoute, accountId);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<AdminAccount>(
    `/api/v1/admin/accounts/${accountTypeRoute}/${accountId}/suspend`,
    { method: "POST", accessToken: token, body: {} },
  );
}

export async function deactivateAdminAccount(
  accessToken: string | null,
  accountTypeRoute: string,
  accountId: string,
): Promise<AdminAccount> {
  if (AppConfig.useDemoData) {
    await delay(200);
    return demoDeactivateAccount(accountTypeRoute, accountId);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<AdminAccount>(
    `/api/v1/admin/accounts/${accountTypeRoute}/${accountId}/deactivate`,
    { method: "POST", accessToken: token, body: {} },
  );
}

export async function listPendingLicenseVerifications(
  accessToken: string | null,
): Promise<PendingLicenseVerificationList> {
  if (AppConfig.useDemoData) {
    await delay(180);
    return getDemoPendingLicenses();
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<PendingLicenseVerificationList>(
    "/api/v1/admin/license-verifications",
    { accessToken: token },
  );
}

export async function verifyDoctorLicense(
  accessToken: string | null,
  doctorId: string,
): Promise<LicenseVerificationResult> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return demoVerifyLicense(doctorId);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<LicenseVerificationResult>(
    `/api/v1/admin/license-verifications/${doctorId}/verify`,
    { method: "POST", accessToken: token, body: {} },
  );
}

export async function rejectDoctorLicense(
  accessToken: string | null,
  doctorId: string,
  reason: string,
): Promise<LicenseVerificationResult> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return demoRejectLicense(doctorId, reason);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<LicenseVerificationResult>(
    `/api/v1/admin/license-verifications/${doctorId}/reject`,
    { method: "POST", accessToken: token, body: { reason } },
  );
}

export async function listDisputes(
  accessToken: string | null,
  status?: string,
): Promise<DisputeList> {
  if (AppConfig.useDemoData) {
    await delay(180);
    return getDemoDisputes(status);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<DisputeList>("/api/v1/admin/disputes", {
    accessToken: token,
    query: { status },
  });
}

export async function addDisputeNotes(
  accessToken: string | null,
  disputeId: string,
  notes: string,
): Promise<Dispute> {
  if (AppConfig.useDemoData) {
    await delay(200);
    return demoAddDisputeNotes(disputeId, notes);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<Dispute>(`/api/v1/admin/disputes/${disputeId}/notes`, {
    method: "POST",
    accessToken: token,
    body: { notes },
  });
}

export async function closeDispute(
  accessToken: string | null,
  disputeId: string,
  closingNotes?: string,
): Promise<Dispute> {
  if (AppConfig.useDemoData) {
    await delay(200);
    return demoCloseDispute(disputeId, closingNotes);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<Dispute>(`/api/v1/admin/disputes/${disputeId}/close`, {
    method: "POST",
    accessToken: token,
    body: { closingNotes },
  });
}

export async function getPlatformConfiguration(
  accessToken: string | null,
): Promise<PlatformConfiguration> {
  if (AppConfig.useDemoData) {
    await delay(160);
    return getDemoPlatformConfig();
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<PlatformConfiguration>("/api/v1/admin/platform-configuration", {
    accessToken: token,
  });
}

export async function updatePlatformConfiguration(
  accessToken: string | null,
  config: Omit<PlatformConfiguration, "updatedByAdminUserId" | "updatedAtUtc">,
): Promise<PlatformConfiguration> {
  if (AppConfig.useDemoData) {
    await delay(240);
    return demoUpdatePlatformConfig(config);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<PlatformConfiguration>("/api/v1/admin/platform-configuration", {
    method: "PUT",
    accessToken: token,
    body: config,
  });
}

export async function exportAdminAnalytics(
  accessToken: string | null,
  reportType: AdminAnalyticsReportType,
  from: string,
  to: string,
): Promise<{ blob: Blob; fileName: string }> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return {
      blob: createDemoAdminCsv(reportType, from, to),
      fileName: `admin-${reportType}-${from}_${to}.csv`,
    };
  }
  const token = ensureAuthenticated(accessToken);
  return apiBlob("/api/v1/admin/analytics/export", {
    accessToken: token,
    query: { reportType, from, to },
  });
}
