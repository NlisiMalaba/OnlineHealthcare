export type PharmacyIncomingOrder = {
  orderId: string;
  prescriptionId: string;
  patientId: string;
  medicationSku: string;
  medicationName: string;
  dosage: string;
  frequency: string;
  durationDays: number;
  specialInstructions: string | null;
  deliveryType: string;
  deliveryAddress: string | null;
  status: string;
  paymentStatus: string;
  placedAtUtc: string;
};

export type PharmacyOrderStatusCount = {
  status: string;
  count: number;
};

export type InventoryItem = {
  id: string;
  pharmacyId: string;
  medicationName: string;
  medicationSku: string;
  quantity: number;
  lowStockThreshold: number;
  isOutOfStock: boolean;
  updatedAtUtc: string;
};

export type PharmacyDailySummary = {
  summaryDate: string;
  fulfilledOrderCount: number;
  revenueAmount: number;
  currency: string;
  pendingDeliveryCount: number;
  pendingPickupCount: number;
};

export type PharmacyDashboard = {
  incomingOrders: PharmacyIncomingOrder[];
  orderStatusCounts: PharmacyOrderStatusCount[];
  inventoryLevels: InventoryItem[];
  todaySummary: PharmacyDailySummary;
};

export type MedicationOrder = {
  id: string;
  patientId: string;
  pharmacyId: string;
  prescriptionId: string;
  medicationSku: string;
  medicationName: string;
  dosage: string;
  frequency: string;
  durationDays: number;
  specialInstructions: string | null;
  deliveryType: string;
  deliveryAddress: string | null;
  status: string;
  deliveryAgentName: string | null;
  trackingUrl: string | null;
  rejectionReason: string | null;
  clarificationMessage: string | null;
  createdAtUtc: string;
};

export type AddInventoryItemInput = {
  medicationName: string;
  medicationSku: string;
  quantity: number;
  lowStockThreshold?: number | null;
};
