"use client";

import { useCallback, useEffect, useState, type FormEvent } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import {
  addPharmacyInventoryItem,
  getPharmacyDashboard,
  markPharmacyInventoryOutOfStock,
  updatePharmacyInventoryQuantity,
} from "@/lib/api/pharmacy-dashboard";
import type { InventoryItem } from "@/lib/types/pharmacy-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  DataTable,
  ErrorBanner,
  LoadingBlock,
  Panel,
} from "@/components/shared/ui";

export function PharmacyInventoryView() {
  const { accessToken } = useAuth();
  const [items, setItems] = useState<InventoryItem[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<string | null>(null);
  const [name, setName] = useState("");
  const [sku, setSku] = useState("");
  const [quantity, setQuantity] = useState("50");
  const [threshold, setThreshold] = useState("20");

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const dashboard = await getPharmacyDashboard(accessToken);
      setItems(dashboard.inventoryLevels);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load inventory.");
    } finally {
      setLoading(false);
    }
  }, [accessToken]);

  useEffect(() => {
    void load();
  }, [load]);

  async function onAdd(event: FormEvent) {
    event.preventDefault();
    setError(null);
    try {
      await addPharmacyInventoryItem(accessToken, {
        medicationName: name.trim(),
        medicationSku: sku.trim(),
        quantity: Number(quantity),
        lowStockThreshold: Number(threshold),
      });
      setName("");
      setSku("");
      setQuantity("50");
      setThreshold("20");
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to add inventory item.");
    }
  }

  async function onUpdateQty(item: InventoryItem) {
    const next = window.prompt(`New quantity for ${item.medicationName}`, String(item.quantity));
    if (next == null) return;
    const parsed = Number(next);
    if (!Number.isFinite(parsed) || parsed < 0) {
      setError("Quantity must be a non-negative number.");
      return;
    }
    setBusyId(item.id);
    setError(null);
    try {
      await updatePharmacyInventoryQuantity(accessToken, item.id, parsed);
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to update quantity.");
    } finally {
      setBusyId(null);
    }
  }

  async function onMarkOut(item: InventoryItem) {
    setBusyId(item.id);
    setError(null);
    try {
      await markPharmacyInventoryOutOfStock(accessToken, item.id);
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to mark out of stock.");
    } finally {
      setBusyId(null);
    }
  }

  if (loading && items.length === 0) {
    return <LoadingBlock label="Loading inventory…" />;
  }

  return (
    <div className="stack-lg">
      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}

      <Panel title="Add stock" subtitle="Add a new medication to inventory">
        <form className="inventory-form" onSubmit={onAdd}>
          <label>
            Medication name
            <input value={name} onChange={(e) => setName(e.target.value)} required />
          </label>
          <label>
            SKU
            <input value={sku} onChange={(e) => setSku(e.target.value)} required />
          </label>
          <label>
            Quantity
            <input
              type="number"
              min={0}
              value={quantity}
              onChange={(e) => setQuantity(e.target.value)}
              required
            />
          </label>
          <label>
            Low-stock threshold
            <input
              type="number"
              min={0}
              value={threshold}
              onChange={(e) => setThreshold(e.target.value)}
              required
            />
          </label>
          <button type="submit" className="btn btn--primary">
            Add item
          </button>
        </form>
      </Panel>

      <Panel title="Inventory" subtitle="Update quantities or mark out of stock">
        <DataTable
          columns={["Medication", "SKU", "Qty", "Threshold", "Updated", "Actions"]}
          emptyMessage="No inventory items."
          rows={items.map((item) => [
            item.medicationName,
            item.medicationSku,
            String(item.quantity),
            String(item.lowStockThreshold),
            formatDateTime(item.updatedAtUtc),
            <div key={item.id} className="row-actions">
              <Badge
                tone={
                  item.isOutOfStock
                    ? "danger"
                    : item.quantity <= item.lowStockThreshold
                      ? "warning"
                      : "success"
                }
              >
                {item.isOutOfStock
                  ? "Out of stock"
                  : item.quantity <= item.lowStockThreshold
                    ? "Low"
                    : "OK"}
              </Badge>
              <button
                type="button"
                className="btn btn--ghost"
                disabled={busyId === item.id}
                onClick={() => void onUpdateQty(item)}
              >
                Update qty
              </button>
              <button
                type="button"
                className="btn btn--ghost"
                disabled={busyId === item.id || item.isOutOfStock}
                onClick={() => void onMarkOut(item)}
              >
                Mark out of stock
              </button>
            </div>,
          ])}
        />
      </Panel>
    </div>
  );
}
