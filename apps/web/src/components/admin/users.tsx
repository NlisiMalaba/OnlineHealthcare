"use client";

import { useCallback, useEffect, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import {
  approveAdminAccount,
  deactivateAdminAccount,
  listAdminAccounts,
  suspendAdminAccount,
} from "@/lib/api/admin-dashboard";
import {
  accountTypeToRoute,
  type AdminAccount,
} from "@/lib/types/admin-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  DataTable,
  ErrorBanner,
  LoadingBlock,
  Panel,
} from "@/components/shared/ui";

function statusTone(
  status: string,
): "neutral" | "success" | "warning" | "info" | "danger" {
  switch (status.toLowerCase()) {
    case "active":
      return "success";
    case "pending":
      return "warning";
    case "suspended":
      return "info";
    case "rejected":
    case "deactivated":
      return "danger";
    default:
      return "neutral";
  }
}

export function AdminUsersView() {
  const { accessToken } = useAuth();
  const [accountType, setAccountType] = useState("");
  const [status, setStatus] = useState("");
  const [includeDeactivated, setIncludeDeactivated] = useState(false);
  const [items, setItems] = useState<AdminAccount[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<string | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const list = await listAdminAccounts(accessToken, {
        accountType: accountType || undefined,
        status: status || undefined,
        includeDeactivated,
      });
      setItems(list.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load accounts.");
    } finally {
      setLoading(false);
    }
  }, [accessToken, accountType, status, includeDeactivated]);

  useEffect(() => {
    void load();
  }, [load]);

  async function runAction(
    account: AdminAccount,
    action: "approve" | "suspend" | "deactivate",
  ) {
    const route = accountTypeToRoute(String(account.accountType));
    setBusyId(account.accountId);
    setError(null);
    try {
      if (action === "approve") {
        await approveAdminAccount(accessToken, route, account.accountId);
      } else if (action === "suspend") {
        await suspendAdminAccount(accessToken, route, account.accountId);
      } else {
        const ok = window.confirm(
          `Permanently deactivate ${account.displayName}?`,
        );
        if (!ok) return;
        await deactivateAdminAccount(accessToken, route, account.accountId);
      }
      await load();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Action failed.");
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
          Account type
          <select
            value={accountType}
            onChange={(e) => setAccountType(e.target.value)}
          >
            <option value="">All</option>
            <option value="doctor">Doctor</option>
            <option value="pharmacy">Pharmacy</option>
            <option value="lab-partner">Lab partner</option>
          </select>
        </label>
        <label>
          Status
          <select value={status} onChange={(e) => setStatus(e.target.value)}>
            <option value="">All</option>
            <option value="active">Active</option>
            <option value="pending">Pending</option>
            <option value="suspended">Suspended</option>
            <option value="rejected">Rejected</option>
          </select>
        </label>
        <label className="checkbox-field">
          <input
            type="checkbox"
            checked={includeDeactivated}
            onChange={(e) => setIncludeDeactivated(e.target.checked)}
          />
          Include deactivated
        </label>
        <button type="submit" className="btn btn--primary">
          Refresh
        </button>
      </form>

      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}

      {loading ? (
        <LoadingBlock label="Loading accounts…" />
      ) : (
        <Panel
          title="User management"
          subtitle="Approve, suspend, or permanently deactivate provider accounts"
        >
          <DataTable
            columns={["Name", "Type", "Email", "Status", "Updated", "Actions"]}
            emptyMessage="No accounts match the filters."
            rows={items.map((account) => [
              account.displayName,
              String(account.accountType),
              <div key={`${account.accountId}-email`}>
                {account.email}
                <div className="muted-line">{account.phoneNumber}</div>
              </div>,
              <Badge key={`${account.accountId}-st`} tone={statusTone(account.status)}>
                {account.status}
              </Badge>,
              formatDateTime(account.updatedAtUtc),
              <div key={`${account.accountId}-actions`} className="row-actions">
                <button
                  type="button"
                  className="btn btn--ghost"
                  disabled={busyId === account.accountId || account.isDeactivated}
                  onClick={() => void runAction(account, "approve")}
                >
                  Approve
                </button>
                <button
                  type="button"
                  className="btn btn--ghost"
                  disabled={busyId === account.accountId || account.isDeactivated}
                  onClick={() => void runAction(account, "suspend")}
                >
                  Suspend
                </button>
                <button
                  type="button"
                  className="btn btn--ghost"
                  disabled={busyId === account.accountId || account.isDeactivated}
                  onClick={() => void runAction(account, "deactivate")}
                >
                  Deactivate
                </button>
              </div>,
            ])}
          />
        </Panel>
      )}
    </div>
  );
}
