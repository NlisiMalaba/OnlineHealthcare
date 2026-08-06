"use client";

import Link from "next/link";
import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { AppConfig } from "@/lib/config";
import { getLabPartnerDashboard } from "@/lib/api/lab-dashboard";
import type { LabPartnerDashboard } from "@/lib/types/lab-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  DataTable,
  ErrorBanner,
  LoadingBlock,
  Panel,
  StatCard,
} from "@/components/shared/ui";

export function LabOverview() {
  const { labPartnerCode } = useAuth();
  const code = labPartnerCode ?? AppConfig.defaultLabPartnerCode;
  const [data, setData] = useState<LabPartnerDashboard | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      setData(await getLabPartnerDashboard(code));
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load dashboard.");
    } finally {
      setLoading(false);
    }
  }, [code]);

  useEffect(() => {
    void load();
  }, [load]);

  if (loading && !data) {
    return <LoadingBlock label="Loading lab overview…" />;
  }

  if (error && !data) {
    return <ErrorBanner message={error} onRetry={() => void load()} />;
  }

  if (!data) {
    return <ErrorBanner message="No dashboard data." onRetry={() => void load()} />;
  }

  const openLab = data.openOrders.filter((o) => o.orderType === "LabResult").length;
  const openRad = data.openOrders.filter((o) => o.orderType === "Radiology").length;

  return (
    <div className="stack-lg">
      {!AppConfig.useDemoData ? (
        <div className="live-banner" role="status">
          Live mode: uploads go to API webhooks. Order queue listing is not yet
          exposed by the API — use demo mode to exercise the full queue UI.
        </div>
      ) : null}

      <div className="stat-grid">
        <StatCard label="Open orders" value={String(data.openOrders.length)} />
        <StatCard label="Open lab results" value={String(openLab)} />
        <StatCard label="Open radiology" value={String(openRad)} />
        <StatCard
          label="Completed today"
          value={String(data.completedTodayCount)}
          hint={`${data.criticalUploadsToday} critical`}
        />
      </div>

      <Panel
        title="Order queue preview"
        subtitle={`Partner ${data.labPartnerCode}`}
        action={
          <Link href="/lab/orders" className="btn btn--ghost">
            View all
          </Link>
        }
      >
        <DataTable
          columns={["Reference", "Test", "Type", "Received", "Flags"]}
          emptyMessage="No open orders in the queue."
          rows={data.openOrders.slice(0, 5).map((o) => [
            o.labPartnerOrderReference,
            <div key={o.labOrderId}>
              <strong>{o.testName}</strong>
              <div className="muted-line">{o.testCode}</div>
            </div>,
            o.orderType,
            formatDateTime(o.receivedAtUtc),
            o.isCriticalExpected ? (
              <Badge key={`${o.labOrderId}-c`} tone="danger">
                Critical watch
              </Badge>
            ) : (
              <Badge key={`${o.labOrderId}-n`} tone="neutral">
                Routine
              </Badge>
            ),
          ])}
        />
      </Panel>

      <div className="grid-2">
        <Panel title="Upload lab result" subtitle="Requirement 21.4">
          <p className="muted-line">
            Attach a result file to an order reference. Critical results alert the
            ordering doctor.
          </p>
          <Link href="/lab/results" className="btn btn--primary" style={{ marginTop: "0.85rem" }}>
            Open result upload
          </Link>
        </Panel>
        <Panel title="Upload radiology report" subtitle="Requirement 21.7">
          <p className="muted-line">
            Upload the written report plus associated imaging files for a radiology
            order.
          </p>
          <Link
            href="/lab/radiology"
            className="btn btn--primary"
            style={{ marginTop: "0.85rem" }}
          >
            Open radiology upload
          </Link>
        </Panel>
      </div>
    </div>
  );
}
