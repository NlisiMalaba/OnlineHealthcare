"use client";

import { useMemo, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { exportAdminAnalytics } from "@/lib/api/admin-dashboard";
import type { AdminAnalyticsReportType } from "@/lib/types/admin-dashboard";
import { defaultAnalyticsRange } from "@/lib/format";
import {
  ErrorBanner,
  Panel,
} from "@/components/shared/ui";

const REPORT_OPTIONS: { value: AdminAnalyticsReportType; label: string }[] = [
  { value: "consultationVolumes", label: "Consultation volumes" },
  { value: "revenue", label: "Revenue" },
  { value: "userGrowth", label: "User growth" },
  { value: "geographicDistribution", label: "Geographic distribution" },
];

export function AdminAnalyticsView() {
  const { accessToken } = useAuth();
  const initial = useMemo(() => defaultAnalyticsRange(), []);
  const [from, setFrom] = useState(initial.from);
  const [to, setTo] = useState(initial.to);
  const [reportType, setReportType] =
    useState<AdminAnalyticsReportType>("consultationVolumes");
  const [error, setError] = useState<string | null>(null);
  const [exporting, setExporting] = useState(false);

  async function onExport() {
    setExporting(true);
    setError(null);
    try {
      const { blob, fileName } = await exportAdminAnalytics(
        accessToken,
        reportType,
        from,
        to,
      );
      const url = URL.createObjectURL(blob);
      const anchor = document.createElement("a");
      anchor.href = url;
      anchor.download = fileName;
      anchor.click();
      URL.revokeObjectURL(url);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Export failed.");
    } finally {
      setExporting(false);
    }
  }

  return (
    <div className="stack-lg">
      {error ? <ErrorBanner message={error} /> : null}

      <Panel
        title="Exportable analytics"
        subtitle="Consultation volumes, revenue, user growth, and geographic distribution"
      >
        <div className="export-row">
          <label>
            From
            <input
              type="date"
              value={from}
              onChange={(e) => setFrom(e.target.value)}
              required
            />
          </label>
          <label>
            To
            <input
              type="date"
              value={to}
              onChange={(e) => setTo(e.target.value)}
              required
            />
          </label>
          <label>
            Report type
            <select
              value={reportType}
              onChange={(e) =>
                setReportType(e.target.value as AdminAnalyticsReportType)
              }
            >
              {REPORT_OPTIONS.map((opt) => (
                <option key={opt.value} value={opt.value}>
                  {opt.label}
                </option>
              ))}
            </select>
          </label>
          <button
            type="button"
            className="btn btn--primary"
            disabled={exporting}
            onClick={() => void onExport()}
          >
            {exporting ? "Exporting…" : "Export CSV"}
          </button>
        </div>
      </Panel>
    </div>
  );
}
