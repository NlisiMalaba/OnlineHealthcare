"use client";

import { useCallback, useEffect, useMemo, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { getDoctorDashboard } from "@/lib/api/doctor-dashboard";
import type { DoctorPatientListItem } from "@/lib/types/doctor-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  DataTable,
  ErrorBanner,
  LoadingBlock,
  Panel,
} from "@/components/doctor/ui";

export function DoctorPatientsView() {
  const { accessToken } = useAuth();
  const [patients, setPatients] = useState<DoctorPatientListItem[]>([]);
  const [query, setQuery] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const dashboard = await getDoctorDashboard(accessToken);
      setPatients(dashboard.patients);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load patients.");
    } finally {
      setLoading(false);
    }
  }, [accessToken]);

  useEffect(() => {
    void load();
  }, [load]);

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    if (!q) return patients;
    return patients.filter((p) => p.patientName.toLowerCase().includes(q));
  }, [patients, query]);

  if (loading) {
    return <LoadingBlock label="Loading patient list…" />;
  }

  if (error) {
    return <ErrorBanner message={error} onRetry={() => void load()} />;
  }

  return (
    <Panel
      title="Patient list"
      subtitle="Name, last consultation, and active prescriptions"
      action={
        <label className="search-field">
          <span className="sr-only">Search patients</span>
          <input
            type="search"
            value={query}
            onChange={(e) => setQuery(e.target.value)}
            placeholder="Search by name"
            aria-label="Search patients by name"
          />
        </label>
      }
    >
      <DataTable
        columns={["Patient", "Last consultation", "Active prescriptions"]}
        emptyMessage="No patients match your search."
        rows={filtered.map((p) => [
          p.patientName,
          formatDateTime(p.lastConsultationAtUtc),
          p.activePrescriptions.length === 0
            ? "—"
            : p.activePrescriptions
                .map((rx) => `${rx.medicationName} (exp ${formatDateTime(rx.expiresAtUtc)})`)
                .join("; "),
        ])}
      />
    </Panel>
  );
}
