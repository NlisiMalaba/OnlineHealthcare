"use client";

import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { getAdminDashboardMetrics } from "@/lib/api/admin-dashboard";
import type { AdminDashboardMetrics } from "@/lib/types/admin-dashboard";
import { formatDate, formatMoney, toDateInputValue } from "@/lib/format";
import {
  DataTable,
  ErrorBanner,
  LoadingBlock,
  Panel,
  StatCard,
} from "@/components/shared/ui";

export function AdminOverview() {
  const { accessToken } = useAuth();
  const [date, setDate] = useState(toDateInputValue(new Date()));
  const [appliedDate, setAppliedDate] = useState(toDateInputValue(new Date()));
  const [metrics, setMetrics] = useState<AdminDashboardMetrics | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      setMetrics(await getAdminDashboardMetrics(accessToken, appliedDate));
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load metrics.");
    } finally {
      setLoading(false);
    }
  }, [accessToken, appliedDate]);

  useEffect(() => {
    void load();
  }, [load]);

  return (
    <div className="stack-lg">
      <form
        className="range-bar"
        onSubmit={(e) => {
          e.preventDefault();
          setAppliedDate(date);
        }}
      >
        <label>
          Metrics date
          <input
            type="date"
            value={date}
            onChange={(e) => setDate(e.target.value)}
            required
          />
        </label>
        <button type="submit" className="btn btn--primary">
          Apply
        </button>
      </form>

      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}

      {loading ? (
        <LoadingBlock label="Loading platform metrics…" />
      ) : metrics ? (
        <>
          <p className="freshness">Platform metrics for {formatDate(metrics.metricsDate)}</p>
          <div className="stat-grid">
            <StatCard label="Patients" value={String(metrics.totalPatients)} />
            <StatCard label="Doctors" value={String(metrics.totalDoctors)} />
            <StatCard label="Pharmacies" value={String(metrics.totalPharmacies)} />
            <StatCard label="Lab partners" value={String(metrics.totalLabPartners)} />
          </div>
          <div className="stat-grid">
            <StatCard
              label="Daily active users"
              value={String(metrics.dailyActiveUsers)}
            />
            <StatCard
              label="Completed transactions"
              value={String(metrics.completedTransactionCount)}
            />
          </div>
          <Panel title="Transaction volumes" subtitle="By currency">
            <DataTable
              columns={["Currency", "Volume", "Completed count"]}
              emptyMessage="No transaction volume data."
              rows={metrics.transactionVolumes.map((v) => [
                v.currency,
                formatMoney(v.totalAmountMinorUnits, v.currency),
                String(v.completedTransactionCount),
              ])}
            />
          </Panel>
        </>
      ) : null}
    </div>
  );
}
