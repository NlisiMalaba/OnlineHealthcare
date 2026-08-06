import type {
  AddInventoryItemInput,
  InventoryItem,
  MedicationOrder,
  PharmacyDailySummary,
  PharmacyDashboard,
  PharmacyIncomingOrder,
} from "@/lib/types/pharmacy-dashboard";
import { toDateInputValue } from "@/lib/format";

const DEMO_PHARMACY_ID = "11111111-1111-1111-1111-111111111111";

type DemoPharmacyState = {
  orders: PharmacyIncomingOrder[];
  inventory: InventoryItem[];
  nextOrderSeq: number;
};

function createInitialState(): DemoPharmacyState {
  const now = Date.now();
  return {
    nextOrderSeq: 3,
    orders: [
      {
        orderId: "o-1001",
        prescriptionId: "rx-901",
        patientId: "p-1",
        medicationSku: "AMOX-500",
        medicationName: "Amoxicillin",
        dosage: "500 mg",
        frequency: "3 times daily",
        durationDays: 7,
        specialInstructions: "Take with food",
        deliveryType: "Delivery",
        deliveryAddress: "12 Samora Machel Ave, Harare",
        status: "Pending",
        paymentStatus: "Paid",
        placedAtUtc: new Date(now - 15 * 60_000).toISOString(),
      },
      {
        orderId: "o-1002",
        prescriptionId: "rx-902",
        patientId: "p-2",
        medicationSku: "METF-850",
        medicationName: "Metformin",
        dosage: "850 mg",
        frequency: "Twice daily",
        durationDays: 30,
        specialInstructions: null,
        deliveryType: "Pickup",
        deliveryAddress: null,
        status: "Confirmed",
        paymentStatus: "Paid",
        placedAtUtc: new Date(now - 2 * 60 * 60_000).toISOString(),
      },
      {
        orderId: "o-1003",
        prescriptionId: "rx-903",
        patientId: "p-3",
        medicationSku: "ATOR-20",
        medicationName: "Atorvastatin",
        dosage: "20 mg",
        frequency: "Once daily",
        durationDays: 30,
        specialInstructions: "Evening dose",
        deliveryType: "Delivery",
        deliveryAddress: "45 Borrowdale Rd, Harare",
        status: "Dispatched",
        paymentStatus: "Paid",
        placedAtUtc: new Date(now - 5 * 60 * 60_000).toISOString(),
      },
    ],
    inventory: [
      {
        id: "inv-1",
        pharmacyId: DEMO_PHARMACY_ID,
        medicationName: "Amoxicillin",
        medicationSku: "AMOX-500",
        quantity: 120,
        lowStockThreshold: 30,
        isOutOfStock: false,
        updatedAtUtc: new Date(now - 86_400_000).toISOString(),
      },
      {
        id: "inv-2",
        pharmacyId: DEMO_PHARMACY_ID,
        medicationName: "Metformin",
        medicationSku: "METF-850",
        quantity: 18,
        lowStockThreshold: 25,
        isOutOfStock: false,
        updatedAtUtc: new Date(now - 43_200_000).toISOString(),
      },
      {
        id: "inv-3",
        pharmacyId: DEMO_PHARMACY_ID,
        medicationName: "Paracetamol",
        medicationSku: "PARA-500",
        quantity: 0,
        lowStockThreshold: 40,
        isOutOfStock: true,
        updatedAtUtc: new Date(now - 3_600_000).toISOString(),
      },
    ],
  };
}

let demoState: DemoPharmacyState | null = null;

function state(): DemoPharmacyState {
  if (!demoState) demoState = createInitialState();
  return demoState;
}

function statusCounts(orders: PharmacyIncomingOrder[]) {
  const map = new Map<string, number>();
  for (const order of orders) {
    map.set(order.status, (map.get(order.status) ?? 0) + 1);
  }
  return [...map.entries()].map(([status, count]) => ({ status, count }));
}

function todaySummary(orders: PharmacyIncomingOrder[]): PharmacyDailySummary {
  const fulfilled = orders.filter((o) => o.status === "Delivered").length;
  const pendingDelivery = orders.filter(
    (o) =>
      o.deliveryType === "Delivery" &&
      (o.status === "Confirmed" || o.status === "Dispatched" || o.status === "Pending"),
  ).length;
  const pendingPickup = orders.filter(
    (o) => o.deliveryType === "Pickup" && (o.status === "Confirmed" || o.status === "Pending"),
  ).length;

  return {
    summaryDate: toDateInputValue(new Date()),
    fulfilledOrderCount: fulfilled + 6,
    revenueAmount: 428.5 + fulfilled * 12.5,
    currency: "USD",
    pendingDeliveryCount: pendingDelivery,
    pendingPickupCount: pendingPickup,
  };
}

export function getDemoPharmacyDashboard(): PharmacyDashboard {
  const s = state();
  return {
    incomingOrders: [...s.orders].sort(
      (a, b) => new Date(b.placedAtUtc).getTime() - new Date(a.placedAtUtc).getTime(),
    ),
    orderStatusCounts: statusCounts(s.orders),
    inventoryLevels: [...s.inventory],
    todaySummary: todaySummary(s.orders),
  };
}

export function getDemoPharmacyDailySummary(date?: string): PharmacyDailySummary {
  const summary = todaySummary(state().orders);
  if (date) return { ...summary, summaryDate: date };
  return summary;
}

export function maybeInjectDemoIncomingOrder(): PharmacyIncomingOrder | null {
  const s = state();
  // ~25% chance on each poll tick while under a soft cap
  if (s.orders.length >= 8 || Math.random() > 0.25) return null;
  const seq = s.nextOrderSeq++;
  const order: PharmacyIncomingOrder = {
    orderId: `o-1${String(seq).padStart(3, "0")}`,
    prescriptionId: `rx-9${String(seq).padStart(2, "0")}`,
    patientId: `p-${seq}`,
    medicationSku: "IBUP-400",
    medicationName: "Ibuprofen",
    dosage: "400 mg",
    frequency: "As needed",
    durationDays: 5,
    specialInstructions: null,
    deliveryType: seq % 2 === 0 ? "Delivery" : "Pickup",
    deliveryAddress: seq % 2 === 0 ? "8 Leopold Takawira St, Harare" : null,
    status: "Pending",
    paymentStatus: "Paid",
    placedAtUtc: new Date().toISOString(),
  };
  s.orders = [order, ...s.orders];
  return order;
}

function findOrder(orderId: string): PharmacyIncomingOrder {
  const order = state().orders.find((o) => o.orderId === orderId);
  if (!order) throw new Error("Order not found.");
  return order;
}

function toMedicationOrder(order: PharmacyIncomingOrder): MedicationOrder {
  return {
    id: order.orderId,
    patientId: order.patientId,
    pharmacyId: DEMO_PHARMACY_ID,
    prescriptionId: order.prescriptionId,
    medicationSku: order.medicationSku,
    medicationName: order.medicationName,
    dosage: order.dosage,
    frequency: order.frequency,
    durationDays: order.durationDays,
    specialInstructions: order.specialInstructions,
    deliveryType: order.deliveryType,
    deliveryAddress: order.deliveryAddress,
    status: order.status,
    deliveryAgentName: order.status === "Dispatched" ? "Demo Courier" : null,
    trackingUrl: order.status === "Dispatched" ? "https://example.com/track/demo" : null,
    rejectionReason: null,
    clarificationMessage: null,
    createdAtUtc: order.placedAtUtc,
  };
}

export function demoConfirmOrder(orderId: string): MedicationOrder {
  const order = findOrder(orderId);
  if (order.status !== "Pending" && order.status !== "ClarificationRequested") {
    throw new Error(`Order cannot be confirmed from status ${order.status}.`);
  }
  order.status = "Confirmed";
  return toMedicationOrder(order);
}

export function demoRejectOrder(orderId: string, reason: string): MedicationOrder {
  const order = findOrder(orderId);
  if (order.status !== "Pending" && order.status !== "ClarificationRequested") {
    throw new Error(`Order cannot be rejected from status ${order.status}.`);
  }
  order.status = "Rejected";
  const dto = toMedicationOrder(order);
  dto.rejectionReason = reason;
  return dto;
}

export function demoMarkDispatched(orderId: string): MedicationOrder {
  const order = findOrder(orderId);
  if (order.deliveryType !== "Delivery") {
    throw new Error("Only delivery orders can be dispatched.");
  }
  if (order.status !== "Confirmed") {
    throw new Error(`Order cannot be dispatched from status ${order.status}.`);
  }
  order.status = "Dispatched";
  return toMedicationOrder(order);
}

export function demoCompleteFulfillment(orderId: string): MedicationOrder {
  const order = findOrder(orderId);
  if (order.deliveryType === "Delivery") {
    if (order.status !== "Dispatched") {
      throw new Error("Delivery orders must be dispatched before completion.");
    }
  } else if (order.status !== "Confirmed") {
    throw new Error("Pickup orders must be confirmed before completion.");
  }
  order.status = "Delivered";
  return toMedicationOrder(order);
}

export function demoAddInventory(input: AddInventoryItemInput): InventoryItem {
  const item: InventoryItem = {
    id: `inv-${Date.now()}`,
    pharmacyId: DEMO_PHARMACY_ID,
    medicationName: input.medicationName,
    medicationSku: input.medicationSku,
    quantity: input.quantity,
    lowStockThreshold: input.lowStockThreshold ?? 20,
    isOutOfStock: input.quantity <= 0,
    updatedAtUtc: new Date().toISOString(),
  };
  state().inventory = [item, ...state().inventory];
  return item;
}

export function demoUpdateInventoryQuantity(
  inventoryItemId: string,
  quantity: number,
): InventoryItem {
  const item = state().inventory.find((i) => i.id === inventoryItemId);
  if (!item) throw new Error("Inventory item not found.");
  item.quantity = quantity;
  item.isOutOfStock = quantity <= 0;
  item.updatedAtUtc = new Date().toISOString();
  return { ...item };
}

export function demoMarkOutOfStock(inventoryItemId: string): InventoryItem {
  const item = state().inventory.find((i) => i.id === inventoryItemId);
  if (!item) throw new Error("Inventory item not found.");
  item.quantity = 0;
  item.isOutOfStock = true;
  item.updatedAtUtc = new Date().toISOString();
  return { ...item };
}
