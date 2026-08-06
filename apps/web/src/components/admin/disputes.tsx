"use client";

import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import {
  addDisputeNotes,
  closeDispute,
  listDisputes,
} from "@/lib/api/admin-dashboard";
import type { Dispute } from "@/lib/types/admin-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  ErrorBanner,
  LoadingBlock,
  Panel,
} from "@/components/shared/ui";

export function AdminDisputesView() {
  const { accessToken } = useAuth();
  const [statusFilter, setStatusFilter] = useState("");
  const [items, setItems] = useState<Dispute[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<string | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const list = await listDisputes(accessToken, statusFilter || undefined);
      setItems(list.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load disputes.");
    } finally {
      setLoading(false);
    }
  }, [accessToken, statusFilter]);

  useEffect(() => {
    void load();
  }, [load]);

  async function onAddNotes(disputeId: string) {
    const notes = window.prompt("Resolution notes");
    if (!notes?.trim()) return;
    setBusyId(disputeId);
    setError(null);
    try {
      await addDisputeNotes(accessToken, disputeId, notes.trim());
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to add notes.");
    } finally {
      setBusyId(null);
    }
  }

  async function onClose(disputeId: string) {
    const closingNotes = window.prompt("Closing notes (optional)") ?? undefined;
    setBusyId(disputeId);
    setError(null);
    try {
      await closeDispute(accessToken, disputeId, closingNotes?.trim() || undefined);
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to close dispute.");
    } finally {
      setBusyId(null);
    }
  }

  return (
    <div className="stack-lg">
      <form
        className="range-bar"
        onSubmit={(e) => {
          e.preventDefault();
          void load();
        }}
      >
        <label>
          Status
          <select
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
          >
            <option value="">All</option>
            <option value="Open">Open</option>
            <option value="Closed">Closed</option>
          </select>
        </label>
        <button type="submit" className="btn btn--primary">
          Refresh
        </button>
      </form>

      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}

      {loading ? (
        <LoadingBlock label="Loading disputes…" />
      ) : (
        <Panel
          title="Dispute management"
          subtitle="Add resolution notes and close disputes between parties"
        >
          {items.length === 0 ? (
            <p className="empty-state">No disputes found.</p>
          ) : (
            <ul className="order-cards">
              {items.map((dispute) => (
                <li key={dispute.disputeId} className="order-card">
                  <div className="order-card__header">
                    <div>
                      <h3 className="order-card__title">{dispute.subject}</h3>
                      <p className="muted-line">{dispute.description}</p>
                    </div>
                    <Badge
                      tone={
                        dispute.status.toLowerCase() === "closed"
                          ? "success"
                          : "warning"
                      }
                    >
                      {dispute.status}
                    </Badge>
                  </div>
                  <dl className="order-card__meta">
                    <div>
                      <dt>Reporter</dt>
                      <dd>
                        {dispute.reporterPartyType} ({dispute.reporterUserId})
                      </dd>
                    </div>
                    <div>
                      <dt>Respondent</dt>
                      <dd>
                        {dispute.respondentPartyType} ({dispute.respondentUserId})
                      </dd>
                    </div>
                    <div>
                      <dt>Opened</dt>
                      <dd>{formatDateTime(dispute.createdAtUtc)}</dd>
                    </div>
                    <div>
                      <dt>Closed</dt>
                      <dd>{formatDateTime(dispute.closedAtUtc)}</dd>
                    </div>
                  </dl>
                  {dispute.resolutionNotes ? (
                    <p className="notes-block">
                      <strong>Notes:</strong> {dispute.resolutionNotes}
                    </p>
                  ) : null}
                  {dispute.status.toLowerCase() !== "closed" ? (
                    <div className="order-card__actions">
                      <button
                        type="button"
                        className="btn btn--ghost"
                        disabled={busyId === dispute.disputeId}
                        onClick={() => void onAddNotes(dispute.disputeId)}
                      >
                        Add notes
                      </button>
                      <button
                        type="button"
                        className="btn btn--primary"
                        disabled={busyId === dispute.disputeId}
                        onClick={() => void onClose(dispute.disputeId)}
                      >
                        Close dispute
                      </button>
                    </div>
                  ) : null}
                </li>
              ))}
            </ul>
          )}
        </Panel>
      )}
    </div>
  );
}
