"use client";

import { useCallback, useEffect, useRef, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { AppConfig } from "@/lib/config";
import { getPharmacyDashboard } from "@/lib/api/pharmacy-dashboard";
import type { PharmacyDashboard } from "@/lib/types/pharmacy-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  DataTable,
  ErrorBanner,
  LoadingBlock,
  Panel,
  StatCard,
} from "@/components/shared/ui";

function statusTone(
  status: string,
): "neutral" | "success" | "warning" | "info" | "danger" {
  switch (status.toLowerCase()) {
    case "delivered":
    case "confirmed":
      return "success";
    case "pending":
    case "clarificationrequested":
      return "warning";
    case "dispatched":
    case "preparing":
      return "info";
    case "rejected":
      return "danger";
    default:
      return "neutral";
  }
}

export function PharmacyOverview() {
  const { accessToken } = useAuth();
  const [data, setData] = useState<PharmacyDashboard | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [liveNotice, setLiveNotice] = useState<string | null>(null);
  const knownIdsRef = useRef<Set<string>>(new Set());

  const load = useCallback(
    async (simulateRealtime = false) => {
      if (!simulateRealtime) setLoading(true);
      setError(null);
      try {
        const dashboard = await getPharmacyDashboard(accessToken, {
          simulateRealtime,
        });
        if (simulateRealtime) {
          const newest = dashboard.incomingOrders.find(
            (o) => !knownIdsRef.current.has(o.orderId),
          );
          if (newest) {
            setLiveNotice(
              `New order: ${newest.medicationName} (${newest.deliveryType})`,
            );
          }
        }
        knownIdsRef.current = new Set(
          dashboard.incomingOrders.map((o) => o.orderId),
        );
        setData(dashboard);
      } catch (err) {
        setError(err instanceof Error ? err.message : "Failed to load dashboard.");
      } finally {
        setLoading(false);
      }
    },
    [accessToken],
  );

  useEffect(() => {
    void load(false);
  }, [load]);

  useEffect(() => {
    const id = window.setInterval(() => {
      void load(true);
    }, AppConfig.pharmacyPollIntervalMs);
    return () => window.clearInterval(id);
  }, [load]);

  if (loading && !data) {
    return <LoadingBlock label="Loading pharmacy overview…" />;
  }

  if (error && !data) {
    return <ErrorBanner message={error} onRetry={() => void load(false)} />;
  }

  if (!data) {
    return (
      <ErrorBanner message="No dashboard data available." onRetry={() => void load(false)} />
    );
  }

  const lowStock = data.inventoryLevels.filter(
    (i) => i.isOutOfStock || i.quantity <= i.lowStockThreshold,
  ).length;

  return (
    <div className="stack-lg">
      {liveNotice ? (
        <div className="live-banner" role="status">
          <span className="live-banner__dot" aria-hidden />
          {liveNotice}
          <button
            type="button"
            className="btn btn--ghost"
            onClick={() => setLiveNotice(null)}
          >
            Dismiss
          </button>
        </div>
      ) : null}

      <div className="stat-grid">
        <StatCard
          label="Incoming orders"
          value={String(data.incomingOrders.length)}
          hint="Auto-refreshes for new arrivals"
        />
        <StatCard
          label="Fulfilled today"
          value={String(data.todaySummary.fulfilledOrderCount)}
        />
        <StatCard
          label="Pending deliveries"
          value={String(data.todaySummary.pendingDeliveryCount)}
        />
        <StatCard label="Low / out of stock" value={String(lowStock)} />
      </div>

      <div className="grid-2">
        <Panel title="Order status" subtitle="Current pipeline counts">
          <DataTable
            columns={["Status", "Count"]}
            emptyMessage="No orders yet."
            rows={data.orderStatusCounts.map((s) => [
              <Badge key={s.status} tone={statusTone(s.status)}>
                {s.status}
              </Badge>,
              String(s.count),
            ])}
          />
        </Panel>

        <Panel title="Today’s summary" subtitle={data.todaySummary.summaryDate}>
          <div className="stat-grid stat-grid--compact">
            <StatCard
              label="Revenue"
              value={`${data.todaySummary.currency} ${data.todaySummary.revenueAmount.toFixed(2)}`}
            />
            <StatCard
              label="Pending pickups"
              value={String(data.todaySummary.pendingPickupCount)}
            />
          </div>
        </Panel>
      </div>

      <Panel
        title="Incoming orders"
        subtitle="Prescription details, delivery address, and payment status"
      >
        <DataTable
          columns={[
            "Medication",
            "Dosage",
            "Delivery",
            "Address",
            "Payment",
            "Status",
            "Placed",
          ]}
          emptyMessage="No incoming orders."
          rows={data.incomingOrders.map((o) => [
            <div key={o.orderId}>
              <strong>{o.medicationName}</strong>
              <div className="muted-line">{o.medicationSku}</div>
              {o.specialInstructions ? (
                <div className="muted-line">{o.specialInstructions}</div>
              ) : null}
            </div>,
            `${o.dosage} · ${o.frequency} · ${o.durationDays}d`,
            o.deliveryType,
            o.deliveryAddress ?? "—",
            o.paymentStatus,
            <Badge key={`${o.orderId}-st`} tone={statusTone(o.status)}>
              {o.status}
            </Badge>,
            formatDateTime(o.placedAtUtc),
          ])}
        />
      </Panel>

      <Panel title="Inventory levels" subtitle="Stock snapshot">
        <DataTable
          columns={["Medication", "SKU", "Qty", "Threshold", "State"]}
          emptyMessage="No inventory items."
          rows={data.inventoryLevels.map((i) => [
            i.medicationName,
            i.medicationSku,
            String(i.quantity),
            String(i.lowStockThreshold),
            <Badge
              key={i.id}
              tone={
                i.isOutOfStock
                  ? "danger"
                  : i.quantity <= i.lowStockThreshold
                    ? "warning"
                    : "success"
              }
            >
              {i.isOutOfStock
                ? "Out of stock"
                : i.quantity <= i.lowStockThreshold
                  ? "Low stock"
                  : "In stock"}
            </Badge>,
          ])}
        />
      </Panel>
    </div>
  );
}
