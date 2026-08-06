"use client";

import { useCallback, useEffect, useMemo, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import {
  exportDoctorAnalytics,
  getDoctorPatientAnalytics,
  getDoctorRevenueAnalytics,
} from "@/lib/api/doctor-dashboard";
import type {
  DoctorAnalyticsReportType,
  DoctorPatientAnalytics,
  DoctorRevenueAnalytics,
} from "@/lib/types/doctor-dashboard";
import { defaultAnalyticsRange, formatDate, formatMoney } from "@/lib/format";
import {
  ErrorBanner,
  LoadingBlock,
  Panel,
  SimpleBarList,
  StatCard,
} from "@/components/doctor/ui";

const REPORT_OPTIONS: { value: DoctorAnalyticsReportType; label: string }[] = [
  { value: "revenue", label: "Revenue by period" },
  { value: "revenueByConsultationType", label: "Revenue by consultation type" },
  { value: "newPatients", label: "New patients" },
  { value: "consultationFrequency", label: "Consultation frequency" },
];

export function DoctorAnalyticsView() {
  const { accessToken } = useAuth();
  const initial = useMemo(() => defaultAnalyticsRange(), []);
  const [from, setFrom] = useState(initial.from);
  const [to, setTo] = useState(initial.to);
  const [appliedFrom, setAppliedFrom] = useState(initial.from);
  const [appliedTo, setAppliedTo] = useState(initial.to);
  const [revenue, setRevenue] = useState<DoctorRevenueAnalytics | null>(null);
  const [patients, setPatients] = useState<DoctorPatientAnalytics | null>(null);
  const [reportType, setReportType] =
    useState<DoctorAnalyticsReportType>("revenue");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [exporting, setExporting] = useState(false);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [rev, pat] = await Promise.all([
        getDoctorRevenueAnalytics(accessToken, appliedFrom, appliedTo),
        getDoctorPatientAnalytics(accessToken, appliedFrom, appliedTo),
      ]);
      setRevenue(rev);
      setPatients(pat);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load analytics.");
    } finally {
      setLoading(false);
    }
  }, [accessToken, appliedFrom, appliedTo]);

  useEffect(() => {
    void load();
  }, [load]);

  const applyRange = () => {
    setAppliedFrom(from);
    setAppliedTo(to);
  };

  const onExport = async () => {
    setExporting(true);
    setError(null);
    try {
      const { blob, fileName } = await exportDoctorAnalytics(
        accessToken,
        reportType,
        appliedFrom,
        appliedTo,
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
  };

  const totalEarningsLabel =
    revenue?.totalEarnings
      .map((e) => formatMoney(e.totalAmountMinorUnits, e.currency))
      .join(" · ") ?? "—";

  const maxPeriod =
    revenue?.earningsByPeriod.reduce(
      (m, p) => Math.max(m, p.totalAmountMinorUnits),
      0,
    ) ?? 1;

  const maxType =
    revenue?.earningsByConsultationType.reduce(
      (m, p) => Math.max(m, p.totalAmountMinorUnits),
      0,
    ) ?? 1;

  const maxNew =
    patients?.newPatientsByPeriod.reduce(
      (m, p) => Math.max(m, p.newPatientCount),
      0,
    ) ?? 1;

  const maxFreq =
    patients?.consultationFrequency.reduce(
      (m, p) => Math.max(m, p.consultationCount),
      0,
    ) ?? 1;

  return (
    <div className="stack-lg">
      <form
        className="range-bar"
        onSubmit={(e) => {
          e.preventDefault();
          applyRange();
        }}
      >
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
        <button type="submit" className="btn btn--primary">
          Apply range
        </button>
      </form>

      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}

      {loading ? (
        <LoadingBlock label="Loading analytics…" />
      ) : (
        <>
          <div className="stat-grid">
            <StatCard
              label="Total earnings"
              value={totalEarningsLabel}
              hint={`${formatDate(appliedFrom)} – ${formatDate(appliedTo)}`}
            />
            <StatCard
              label="Active patients"
              value={String(patients?.totalActivePatients ?? 0)}
              hint="Patients with activity in range"
            />
            <StatCard
              label="Payments completed"
              value={String(
                revenue?.totalEarnings.reduce(
                  (s, e) => s + e.completedPaymentCount,
                  0,
                ) ?? 0,
              )}
            />
            <StatCard
              label="New patients (period sum)"
              value={String(
                patients?.newPatientsByPeriod.reduce(
                  (s, p) => s + p.newPatientCount,
                  0,
                ) ?? 0,
              )}
            />
          </div>

          <div className="grid-2">
            <Panel title="Earnings by period" subtitle="Requirement 12.2">
              <SimpleBarList
                emptyMessage="No earnings in this range."
                items={(revenue?.earningsByPeriod ?? []).map((p) => ({
                  label: formatDate(p.periodDate),
                  valueLabel: formatMoney(p.totalAmountMinorUnits, p.currency),
                  ratio: p.totalAmountMinorUnits / maxPeriod,
                }))}
              />
            </Panel>

            <Panel title="Earnings by consultation type" subtitle="Requirement 12.2">
              <SimpleBarList
                emptyMessage="No consultation-type earnings."
                items={(revenue?.earningsByConsultationType ?? []).map((p) => ({
                  label: p.consultationType,
                  valueLabel: formatMoney(p.totalAmountMinorUnits, p.currency),
                  ratio: p.totalAmountMinorUnits / maxType,
                }))}
              />
            </Panel>

            <Panel title="New patients per period" subtitle="Requirement 12.3">
              <SimpleBarList
                emptyMessage="No new patients in this range."
                items={(patients?.newPatientsByPeriod ?? []).map((p) => ({
                  label: formatDate(p.periodDate),
                  valueLabel: String(p.newPatientCount),
                  ratio: p.newPatientCount / maxNew,
                }))}
              />
            </Panel>

            <Panel title="Consultation frequency" subtitle="Requirement 12.3">
              <SimpleBarList
                emptyMessage="No consultations in this range."
                items={(patients?.consultationFrequency ?? []).map((p) => ({
                  label: formatDate(p.periodDate),
                  valueLabel: String(p.consultationCount),
                  ratio: p.consultationCount / maxFreq,
                }))}
              />
            </Panel>
          </div>

          <Panel title="Export analytics" subtitle="Download CSV (Requirement 12.5)">
            <div className="export-row">
              <label>
                Report type
                <select
                  value={reportType}
                  onChange={(e) =>
                    setReportType(e.target.value as DoctorAnalyticsReportType)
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
        </>
      )}
    </div>
  );
}
