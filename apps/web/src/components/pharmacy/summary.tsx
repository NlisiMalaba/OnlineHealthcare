"use client";

import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { getPharmacyDailySummary } from "@/lib/api/pharmacy-dashboard";
import type { PharmacyDailySummary } from "@/lib/types/pharmacy-dashboard";
import { formatDate, toDateInputValue } from "@/lib/format";
import {
  ErrorBanner,
  LoadingBlock,
  Panel,
  StatCard,
} from "@/components/shared/ui";

export function PharmacyDailySummaryView() {
  const { accessToken } = useAuth();
  const [date, setDate] = useState(toDateInputValue(new Date()));
  const [appliedDate, setAppliedDate] = useState(toDateInputValue(new Date()));
  const [summary, setSummary] = useState<PharmacyDailySummary | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await getPharmacyDailySummary(accessToken, appliedDate);
      setSummary(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load daily summary.");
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
          Summary date
          <input
            type="date"
            value={date}
            onChange={(e) => setDate(e.target.value)}
            required
          />
        </label>
        <button type="submit" className="btn btn--primary">
          Load report
        </button>
      </form>

      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}

      {loading ? (
        <LoadingBlock label="Loading daily summary…" />
      ) : summary ? (
        <Panel
          title="Daily summary report"
          subtitle={`Fulfilled orders, revenue, and pending work for ${formatDate(summary.summaryDate)}`}
        >
          <div className="stat-grid">
            <StatCard
              label="Fulfilled orders"
              value={String(summary.fulfilledOrderCount)}
            />
            <StatCard
              label="Revenue"
              value={`${summary.currency} ${summary.revenueAmount.toFixed(2)}`}
            />
            <StatCard
              label="Pending deliveries"
              value={String(summary.pendingDeliveryCount)}
            />
            <StatCard
              label="Pending pickups"
              value={String(summary.pendingPickupCount)}
            />
          </div>
        </Panel>
      ) : null}
    </div>
  );
}
