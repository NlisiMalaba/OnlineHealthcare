import { AppConfig } from "@/lib/config";
import {
  apiBlob,
  apiJson,
  ensureAuthenticated,
} from "@/lib/api/client";
import {
  createDemoCsv,
  createDemoDashboard,
  createDemoPatientAnalytics,
  createDemoRevenueAnalytics,
} from "@/lib/api/demo-data";
import type {
  DoctorAnalyticsReportType,
  DoctorDashboard,
  DoctorPatientAnalytics,
  DoctorRevenueAnalytics,
} from "@/lib/types/doctor-dashboard";

export async function getDoctorDashboard(
  accessToken: string | null,
): Promise<DoctorDashboard> {
  if (AppConfig.useDemoData) {
    await delay(200);
    return createDemoDashboard();
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<DoctorDashboard>("/api/v1/doctor/dashboard", {
    accessToken: token,
  });
}

export async function getDoctorRevenueAnalytics(
  accessToken: string | null,
  from: string,
  to: string,
): Promise<DoctorRevenueAnalytics> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return createDemoRevenueAnalytics(from, to);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<DoctorRevenueAnalytics>("/api/v1/doctor/dashboard/revenue", {
    accessToken: token,
    query: { from, to },
  });
}

export async function getDoctorPatientAnalytics(
  accessToken: string | null,
  from: string,
  to: string,
): Promise<DoctorPatientAnalytics> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return createDemoPatientAnalytics(from, to);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<DoctorPatientAnalytics>("/api/v1/doctor/dashboard/patients", {
    accessToken: token,
    query: { from, to },
  });
}

export async function exportDoctorAnalytics(
  accessToken: string | null,
  reportType: DoctorAnalyticsReportType,
  from: string,
  to: string,
): Promise<{ blob: Blob; fileName: string }> {
  if (AppConfig.useDemoData) {
    await delay(250);
    return {
      blob: createDemoCsv(reportType, from, to),
      fileName: `doctor-${reportType}-${from}_${to}.csv`,
    };
  }
  const token = ensureAuthenticated(accessToken);
  return apiBlob("/api/v1/doctor/dashboard/analytics/export", {
    accessToken: token,
    query: { reportType, from, to },
  });
}

function delay(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}
