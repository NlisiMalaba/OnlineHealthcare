"use client";

import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import {
  listPendingLicenseVerifications,
  rejectDoctorLicense,
  verifyDoctorLicense,
} from "@/lib/api/admin-dashboard";
import type { PendingLicenseVerification } from "@/lib/types/admin-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  ErrorBanner,
  LoadingBlock,
  Panel,
} from "@/components/shared/ui";

export function AdminLicensesView() {
  const { accessToken } = useAuth();
  const [items, setItems] = useState<PendingLicenseVerification[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<string | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const list = await listPendingLicenseVerifications(accessToken);
      setItems(list.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load license queue.");
    } finally {
      setLoading(false);
    }
  }, [accessToken]);

  useEffect(() => {
    void load();
  }, [load]);

  async function onVerify(doctorId: string) {
    setBusyId(doctorId);
    setError(null);
    try {
      await verifyDoctorLicense(accessToken, doctorId);
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Verification failed.");
    } finally {
      setBusyId(null);
    }
  }

  async function onReject(doctorId: string) {
    const reason = window.prompt("Rejection reason (required)");
    if (!reason?.trim()) return;
    setBusyId(doctorId);
    setError(null);
    try {
      await rejectDoctorLicense(accessToken, doctorId, reason.trim());
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Rejection failed.");
    } finally {
      setBusyId(null);
    }
  }

  if (loading && items.length === 0) {
    return <LoadingBlock label="Loading license verification queue…" />;
  }

  return (
    <div className="stack-lg">
      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}

      <Panel
        title="License verification queue"
        subtitle="Review pending doctor registrations and record outcomes"
      >
        {items.length === 0 ? (
          <p className="empty-state">No pending license verifications.</p>
        ) : (
          <ul className="order-cards">
            {items.map((item) => (
              <li key={item.queueItemId} className="order-card">
                <div className="order-card__header">
                  <div>
                    <h3 className="order-card__title">{item.fullName}</h3>
                    <p className="muted-line">
                      {item.specialty} · {item.yearsOfExperience} yrs experience
                    </p>
                  </div>
                  <Badge tone="warning">{item.verificationStatus}</Badge>
                </div>
                <dl className="order-card__meta">
                  <div>
                    <dt>License</dt>
                    <dd>{item.licenseNumber}</dd>
                  </div>
                  <div>
                    <dt>Email</dt>
                    <dd>{item.email}</dd>
                  </div>
                  <div>
                    <dt>Phone</dt>
                    <dd>{item.phoneNumber}</dd>
                  </div>
                  <div>
                    <dt>Clinic</dt>
                    <dd>{item.clinicAddress}</dd>
                  </div>
                  <div>
                    <dt>Queued</dt>
                    <dd>{formatDateTime(item.queuedAtUtc)}</dd>
                  </div>
                  <div>
                    <dt>Registered</dt>
                    <dd>{formatDateTime(item.doctorRegisteredAtUtc)}</dd>
                  </div>
                </dl>
                <div className="order-card__actions">
                  <button
                    type="button"
                    className="btn btn--primary"
                    disabled={busyId === item.doctorId}
                    onClick={() => void onVerify(item.doctorId)}
                  >
                    Approve license
                  </button>
                  <button
                    type="button"
                    className="btn btn--ghost"
                    disabled={busyId === item.doctorId}
                    onClick={() => void onReject(item.doctorId)}
                  >
                    Reject with reason
                  </button>
                </div>
              </li>
            ))}
          </ul>
        )}
      </Panel>
    </div>
  );
}
