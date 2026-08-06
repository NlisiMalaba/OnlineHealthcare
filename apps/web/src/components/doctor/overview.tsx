"use client";

import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { getDoctorDashboard } from "@/lib/api/doctor-dashboard";
import type { DoctorDashboard } from "@/lib/types/doctor-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  DataTable,
  ErrorBanner,
  LoadingBlock,
  Panel,
  StatCard,
} from "@/components/shared/ui";

export function DoctorOverview() {
  const { accessToken } = useAuth();
  const [data, setData] = useState<DoctorDashboard | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const dashboard = await getDoctorDashboard(accessToken);
      setData(dashboard);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load dashboard.");
    } finally {
      setLoading(false);
    }
  }, [accessToken]);

  useEffect(() => {
    void load();
  }, [load]);

  if (loading) {
    return <LoadingBlock label="Loading practice overview…" />;
  }

  if (error) {
    return <ErrorBanner message={error} onRetry={() => void load()} />;
  }

  if (!data) {
    return <ErrorBanner message="No dashboard data available." onRetry={() => void load()} />;
  }

  return (
    <div className="stack-lg">
      <div className="stat-grid">
        <StatCard
          label="Upcoming appointments"
          value={String(data.upcomingAppointments.length)}
        />
        <StatCard
          label="Recent consultations"
          value={String(data.recentConsultations.length)}
        />
        <StatCard
          label="Pending prescriptions"
          value={String(data.pendingPrescriptions.length)}
        />
        <StatCard label="Patients" value={String(data.patients.length)} />
      </div>

      <p className="freshness">
        Updated {formatDateTime(data.generatedAtUtc)} · fresh until{" "}
        {formatDateTime(data.freshUntilUtc)}
      </p>

      <div className="grid-2">
        <Panel title="Upcoming appointments" subtitle="Confirmed and pending visits">
          <DataTable
            columns={["Patient", "When", "Type", "Status"]}
            emptyMessage="No upcoming appointments."
            rows={data.upcomingAppointments.map((a) => [
              a.patientName,
              formatDateTime(a.scheduledAtUtc),
              a.consultationType,
              <Badge
                key={a.appointmentId}
                tone={a.status.toLowerCase() === "confirmed" ? "success" : "warning"}
              >
                {a.status}
              </Badge>,
            ])}
          />
        </Panel>

        <Panel title="Recent consultations" subtitle="Completed visits">
          <DataTable
            columns={["Patient", "Completed", "Type"]}
            emptyMessage="No recent consultations."
            rows={data.recentConsultations.map((c) => [
              c.patientName,
              formatDateTime(c.completedAtUtc),
              c.consultationType,
            ])}
          />
        </Panel>
      </div>

      <Panel title="Pending prescriptions" subtitle="Awaiting fulfillment or review">
        <DataTable
          columns={["Patient", "Medication", "Dosage", "Frequency", "Issued", "Expires"]}
          emptyMessage="No pending prescriptions."
          rows={data.pendingPrescriptions.map((p) => [
            p.patientName,
            p.medicationName,
            p.dosage,
            p.frequency,
            formatDateTime(p.issuedAtUtc),
            formatDateTime(p.expiresAtUtc),
          ])}
        />
      </Panel>
    </div>
  );
}
