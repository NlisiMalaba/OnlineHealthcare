export type LabOrderQueueItem = {
  labOrderId: string;
  labPartnerOrderReference: string;
  patientId: string;
  patientLabel: string;
  testCode: string;
  testName: string;
  orderType: "LabResult" | "Radiology";
  status: "Open" | "ResultUploaded" | "RadiologyUploaded";
  clinicalNotes: string | null;
  receivedAtUtc: string;
  isCriticalExpected: boolean;
};

export type LabPartnerDashboard = {
  labPartnerCode: string;
  openOrders: LabOrderQueueItem[];
  completedTodayCount: number;
  criticalUploadsToday: number;
};

export type IngestLabResultResponse = {
  accepted: boolean;
  labResultId: string;
  labOrderId: string;
  storageKey: string;
};

export type IngestRadiologyReportResponse = {
  accepted: boolean;
  radiologyReportId: string;
  labOrderId: string;
  reportStorageKey: string;
  imagingFileCount: number;
};

export type UploadLabResultInput = {
  labPartnerCode: string;
  labPartnerOrderReference: string;
  testCode: string;
  isCritical: boolean;
  resultFile: File;
};

export type UploadRadiologyInput = {
  labPartnerCode: string;
  labPartnerOrderReference: string;
  reportFile: File;
  imagingFiles: File[];
};
