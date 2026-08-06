import type {
  IngestLabResultResponse,
  IngestRadiologyReportResponse,
  LabOrderQueueItem,
  LabPartnerDashboard,
  UploadLabResultInput,
  UploadRadiologyInput,
} from "@/lib/types/lab-dashboard";
import { AppConfig } from "@/lib/config";

type LabDemoState = {
  orders: LabOrderQueueItem[];
  completedTodayCount: number;
  criticalUploadsToday: number;
};

function createInitialState(): LabDemoState {
  const now = Date.now();
  return {
    completedTodayCount: 4,
    criticalUploadsToday: 1,
    orders: [
      {
        labOrderId: "lo-1001",
        labPartnerOrderReference: "LIS-2026-1001",
        patientId: "p-1",
        patientLabel: "Patient · Tendai M.",
        testCode: "CBC",
        testName: "Complete Blood Count",
        orderType: "LabResult",
        status: "Open",
        clinicalNotes: "Routine pre-consult panel",
        receivedAtUtc: new Date(now - 45 * 60_000).toISOString(),
        isCriticalExpected: false,
      },
      {
        labOrderId: "lo-1002",
        labPartnerOrderReference: "LIS-2026-1002",
        patientId: "p-2",
        patientLabel: "Patient · Chipo N.",
        testCode: "TROP-I",
        testName: "Troponin I",
        orderType: "LabResult",
        status: "Open",
        clinicalNotes: "Chest pain workup — flag critical values",
        receivedAtUtc: new Date(now - 2 * 60 * 60_000).toISOString(),
        isCriticalExpected: true,
      },
      {
        labOrderId: "lo-1003",
        labPartnerOrderReference: "LIS-2026-1003",
        patientId: "p-3",
        patientLabel: "Patient · Farai D.",
        testCode: "CXR",
        testName: "Chest X-Ray",
        orderType: "Radiology",
        status: "Open",
        clinicalNotes: "Cough > 2 weeks",
        receivedAtUtc: new Date(now - 5 * 60 * 60_000).toISOString(),
        isCriticalExpected: false,
      },
    ],
  };
}

let state: LabDemoState | null = null;

function demo(): LabDemoState {
  if (!state) state = createInitialState();
  return state;
}

export function getDemoLabDashboard(
  labPartnerCode = AppConfig.defaultLabPartnerCode,
): LabPartnerDashboard {
  const s = demo();
  return {
    labPartnerCode,
    openOrders: [...s.orders].sort(
      (a, b) =>
        new Date(b.receivedAtUtc).getTime() - new Date(a.receivedAtUtc).getTime(),
    ),
    completedTodayCount: s.completedTodayCount,
    criticalUploadsToday: s.criticalUploadsToday,
  };
}

export function demoUploadLabResult(
  input: UploadLabResultInput,
): IngestLabResultResponse {
  const order = demo().orders.find(
    (o) => o.labPartnerOrderReference === input.labPartnerOrderReference,
  );
  if (!order) {
    throw new Error(
      `No open order found for reference ${input.labPartnerOrderReference}.`,
    );
  }
  if (order.orderType !== "LabResult") {
    throw new Error("This order expects a radiology report upload.");
  }

  order.status = "ResultUploaded";
  demo().orders = demo().orders.filter((o) => o.labOrderId !== order.labOrderId);
  demo().completedTodayCount += 1;
  if (input.isCritical) demo().criticalUploadsToday += 1;

  return {
    accepted: true,
    labResultId: `lr-${Date.now()}`,
    labOrderId: order.labOrderId,
    storageKey: `labs/results/${order.labOrderId}/${input.resultFile.name}`,
  };
}

export function demoUploadRadiology(
  input: UploadRadiologyInput,
): IngestRadiologyReportResponse {
  const order = demo().orders.find(
    (o) => o.labPartnerOrderReference === input.labPartnerOrderReference,
  );
  if (!order) {
    throw new Error(
      `No open order found for reference ${input.labPartnerOrderReference}.`,
    );
  }
  if (order.orderType !== "Radiology") {
    throw new Error("This order expects a lab result upload.");
  }
  if (input.imagingFiles.length === 0) {
    throw new Error("At least one imaging file is required.");
  }

  order.status = "RadiologyUploaded";
  demo().orders = demo().orders.filter((o) => o.labOrderId !== order.labOrderId);
  demo().completedTodayCount += 1;

  return {
    accepted: true,
    radiologyReportId: `rr-${Date.now()}`,
    labOrderId: order.labOrderId,
    reportStorageKey: `labs/radiology/${order.labOrderId}/${input.reportFile.name}`,
    imagingFileCount: input.imagingFiles.length,
  };
}
