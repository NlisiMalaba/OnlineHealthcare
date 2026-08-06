"use client";

import Link from "next/link";
import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { AppConfig } from "@/lib/config";
import { getLabPartnerDashboard } from "@/lib/api/lab-dashboard";
import type { LabOrderQueueItem } from "@/lib/types/lab-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  ErrorBanner,
  LoadingBlock,
  Panel,
} from "@/components/shared/ui";

export function LabOrdersView() {
  const { labPartnerCode } = useAuth();
  const code = labPartnerCode ?? AppConfig.defaultLabPartnerCode;
  const [orders, setOrders] = useState<LabOrderQueueItem[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const dashboard = await getLabPartnerDashboard(code);
      setOrders(dashboard.openOrders);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load order queue.");
    } finally {
      setLoading(false);
    }
  }, [code]);

  useEffect(() => {
    void load();
  }, [load]);

  if (loading && orders.length === 0) {
    return <LoadingBlock label="Loading order queue…" />;
  }

  return (
    <div className="stack-lg">
      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}

      <Panel
        title="Incoming order queue"
        subtitle="Orders submitted to this lab partner awaiting result or radiology upload"
      >
        {orders.length === 0 ? (
          <p className="empty-state">
            {AppConfig.useDemoData
              ? "No open orders."
              : "No queue API is available in live mode yet. Use Result Upload or Radiology Upload with a partner order reference from your LIS."}
          </p>
        ) : (
          <ul className="order-cards">
            {orders.map((order) => (
              <li key={order.labOrderId} className="order-card">
                <div className="order-card__header">
                  <div>
                    <h3 className="order-card__title">{order.testName}</h3>
                    <p className="muted-line">
                      {order.patientLabel} · {order.testCode}
                    </p>
                  </div>
                  <div className="row-actions" style={{ marginTop: 0 }}>
                    <Badge tone={order.orderType === "Radiology" ? "info" : "neutral"}>
                      {order.orderType}
                    </Badge>
                    {order.isCriticalExpected ? (
                      <Badge tone="danger">Critical watch</Badge>
                    ) : null}
                  </div>
                </div>
                <dl className="order-card__meta">
                  <div>
                    <dt>Partner reference</dt>
                    <dd>{order.labPartnerOrderReference}</dd>
                  </div>
                  <div>
                    <dt>Received</dt>
                    <dd>{formatDateTime(order.receivedAtUtc)}</dd>
                  </div>
                  <div>
                    <dt>Notes</dt>
                    <dd>{order.clinicalNotes ?? "—"}</dd>
                  </div>
                </dl>
                <div className="order-card__actions">
                  {order.orderType === "LabResult" ? (
                    <Link
                      href={`/lab/results?ref=${encodeURIComponent(order.labPartnerOrderReference)}&test=${encodeURIComponent(order.testCode)}`}
                      className="btn btn--primary"
                    >
                      Upload result
                    </Link>
                  ) : (
                    <Link
                      href={`/lab/radiology?ref=${encodeURIComponent(order.labPartnerOrderReference)}`}
                      className="btn btn--primary"
                    >
                      Upload radiology
                    </Link>
                  )}
                </div>
              </li>
            ))}
          </ul>
        )}
      </Panel>
    </div>
  );
}
