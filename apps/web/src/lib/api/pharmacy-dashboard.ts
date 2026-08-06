import { AppConfig } from "@/lib/config";
import { apiJson, ensureAuthenticated } from "@/lib/api/client";
import {
  demoAddInventory,
  demoCompleteFulfillment,
  demoConfirmOrder,
  demoMarkDispatched,
  demoMarkOutOfStock,
  demoRejectOrder,
  demoUpdateInventoryQuantity,
  getDemoPharmacyDailySummary,
  getDemoPharmacyDashboard,
  maybeInjectDemoIncomingOrder,
} from "@/lib/api/pharmacy-demo";
import type {
  AddInventoryItemInput,
  InventoryItem,
  MedicationOrder,
  PharmacyDailySummary,
  PharmacyDashboard,
} from "@/lib/types/pharmacy-dashboard";

function delay(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

export async function getPharmacyDashboard(
  accessToken: string | null,
  options?: { simulateRealtime?: boolean },
): Promise<PharmacyDashboard> {
  if (AppConfig.useDemoData) {
    await delay(180);
    if (options?.simulateRealtime) {
      maybeInjectDemoIncomingOrder();
    }
    return getDemoPharmacyDashboard();
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<PharmacyDashboard>("/api/v1/pharmacy/dashboard", {
    accessToken: token,
  });
}

export async function getPharmacyDailySummary(
  accessToken: string | null,
  date?: string,
): Promise<PharmacyDailySummary> {
  if (AppConfig.useDemoData) {
    await delay(160);
    return getDemoPharmacyDailySummary(date);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<PharmacyDailySummary>("/api/v1/pharmacy/dashboard/daily-summary", {
    accessToken: token,
    query: { date },
  });
}

export async function confirmPharmacyOrder(
  accessToken: string | null,
  orderId: string,
): Promise<MedicationOrder> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return demoConfirmOrder(orderId);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<MedicationOrder>(`/api/v1/pharmacy/orders/${orderId}/confirm`, {
    method: "POST",
    accessToken: token,
    body: {},
  });
}

export async function rejectPharmacyOrder(
  accessToken: string | null,
  orderId: string,
  reason: string,
): Promise<MedicationOrder> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return demoRejectOrder(orderId, reason);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<MedicationOrder>(`/api/v1/pharmacy/orders/${orderId}/reject`, {
    method: "POST",
    accessToken: token,
    body: { reason },
  });
}

export async function markPharmacyOrderDispatched(
  accessToken: string | null,
  orderId: string,
): Promise<MedicationOrder> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return demoMarkDispatched(orderId);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<MedicationOrder>(
    `/api/v1/pharmacy/orders/${orderId}/mark-dispatched`,
    { method: "POST", accessToken: token, body: {} },
  );
}

export async function completePharmacyOrderFulfillment(
  accessToken: string | null,
  orderId: string,
): Promise<MedicationOrder> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return demoCompleteFulfillment(orderId);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<MedicationOrder>(
    `/api/v1/pharmacy/orders/${orderId}/complete-fulfillment`,
    { method: "POST", accessToken: token, body: {} },
  );
}

export async function addPharmacyInventoryItem(
  accessToken: string | null,
  input: AddInventoryItemInput,
): Promise<InventoryItem> {
  if (AppConfig.useDemoData) {
    await delay(220);
    return demoAddInventory(input);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<InventoryItem>("/api/v1/pharmacy/inventory", {
    method: "POST",
    accessToken: token,
    body: input,
  });
}

export async function updatePharmacyInventoryQuantity(
  accessToken: string | null,
  inventoryItemId: string,
  quantity: number,
): Promise<InventoryItem> {
  if (AppConfig.useDemoData) {
    await delay(200);
    return demoUpdateInventoryQuantity(inventoryItemId, quantity);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<InventoryItem>(
    `/api/v1/pharmacy/inventory/${inventoryItemId}/quantity`,
    {
      method: "PUT",
      accessToken: token,
      body: { quantity },
    },
  );
}

export async function markPharmacyInventoryOutOfStock(
  accessToken: string | null,
  inventoryItemId: string,
): Promise<InventoryItem> {
  if (AppConfig.useDemoData) {
    await delay(200);
    return demoMarkOutOfStock(inventoryItemId);
  }
  const token = ensureAuthenticated(accessToken);
  return apiJson<InventoryItem>(
    `/api/v1/pharmacy/inventory/${inventoryItemId}/mark-out-of-stock`,
    { method: "POST", accessToken: token, body: {} },
  );
}
