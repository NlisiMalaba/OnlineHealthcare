import { AppConfig } from "@/lib/config";
import { apiFormJson } from "@/lib/api/client";
import {
  demoUploadLabResult,
  demoUploadRadiology,
  getDemoLabDashboard,
} from "@/lib/api/lab-demo";
import type {
  IngestLabResultResponse,
  IngestRadiologyReportResponse,
  LabPartnerDashboard,
  UploadLabResultInput,
  UploadRadiologyInput,
} from "@/lib/types/lab-dashboard";

function delay(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

export async function getLabPartnerDashboard(
  labPartnerCode: string,
): Promise<LabPartnerDashboard> {
  // No partner order-queue API yet — dashboard queue is demo-backed.
  // Live uploads still hit webhook endpoints below.
  await delay(AppConfig.useDemoData ? 160 : 40);
  if (AppConfig.useDemoData) {
    return getDemoLabDashboard(labPartnerCode);
  }
  return {
    labPartnerCode,
    openOrders: [],
    completedTodayCount: 0,
    criticalUploadsToday: 0,
  };
}

export async function uploadLabResult(
  input: UploadLabResultInput,
): Promise<IngestLabResultResponse> {
  if (AppConfig.useDemoData) {
    await delay(280);
    return demoUploadLabResult(input);
  }

  const form = new FormData();
  form.append("labPartnerOrderReference", input.labPartnerOrderReference);
  form.append("testCode", input.testCode);
  form.append("isCritical", String(input.isCritical));
  form.append("resultFile", input.resultFile);

  return apiFormJson<IngestLabResultResponse>(
    `/api/v1/labs/webhooks/results/${encodeURIComponent(input.labPartnerCode)}`,
    form,
  );
}

export async function uploadRadiologyReport(
  input: UploadRadiologyInput,
): Promise<IngestRadiologyReportResponse> {
  if (AppConfig.useDemoData) {
    await delay(320);
    return demoUploadRadiology(input);
  }

  const form = new FormData();
  form.append("labPartnerOrderReference", input.labPartnerOrderReference);
  form.append("reportFile", input.reportFile);
  for (const file of input.imagingFiles) {
    form.append("imagingFiles", file);
  }

  return apiFormJson<IngestRadiologyReportResponse>(
    `/api/v1/labs/webhooks/radiology/${encodeURIComponent(input.labPartnerCode)}`,
    form,
  );
}
