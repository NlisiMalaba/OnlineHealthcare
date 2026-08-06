"use client";

import { useCallback, useEffect, useState, type FormEvent } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import {
  getPlatformConfiguration,
  updatePlatformConfiguration,
} from "@/lib/api/admin-dashboard";
import type { PlatformConfiguration } from "@/lib/types/admin-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  ErrorBanner,
  LoadingBlock,
  Panel,
} from "@/components/shared/ui";

type FormState = Omit<
  PlatformConfiguration,
  "updatedByAdminUserId" | "updatedAtUtc"
>;

function toForm(config: PlatformConfiguration): FormState {
  return {
    creditBalanceWarningThresholdPercent:
      config.creditBalanceWarningThresholdPercent,
    creditDefaultRepaymentDueDays: config.creditDefaultRepaymentDueDays,
    instalmentMinimumExpenseMinorUnits: config.instalmentMinimumExpenseMinorUnits,
    instalmentLateFeeMinorUnits: config.instalmentLateFeeMinorUnits,
    instalmentMaxInstalments: config.instalmentMaxInstalments,
    instalmentReminderLeadHours: config.instalmentReminderLeadHours,
    instalmentMissedPaymentGraceHours: config.instalmentMissedPaymentGraceHours,
    earlyCancellationWindowHours: config.earlyCancellationWindowHours,
    defaultLateCancellationRetentionPercent:
      config.defaultLateCancellationRetentionPercent,
    prohibitedContentTerms: [...config.prohibitedContentTerms],
  };
}

export function AdminConfigurationView() {
  const { accessToken } = useAuth();
  const [form, setForm] = useState<FormState | null>(null);
  const [termsText, setTermsText] = useState("");
  const [meta, setMeta] = useState<{ updatedAtUtc: string; updatedBy: string | null } | null>(
    null,
  );
  const [error, setError] = useState<string | null>(null);
  const [saved, setSaved] = useState(false);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    setSaved(false);
    try {
      const config = await getPlatformConfiguration(accessToken);
      setForm(toForm(config));
      setTermsText(config.prohibitedContentTerms.join(", "));
      setMeta({
        updatedAtUtc: config.updatedAtUtc,
        updatedBy: config.updatedByAdminUserId,
      });
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load configuration.");
    } finally {
      setLoading(false);
    }
  }, [accessToken]);

  useEffect(() => {
    void load();
  }, [load]);

  function updateNumber<K extends keyof FormState>(key: K, value: string) {
    if (!form) return;
    const parsed = Number(value);
    setForm({ ...form, [key]: parsed as FormState[K] });
    setSaved(false);
  }

  async function onSubmit(event: FormEvent) {
    event.preventDefault();
    if (!form) return;
    setSaving(true);
    setError(null);
    setSaved(false);
    try {
      const prohibitedContentTerms = termsText
        .split(",")
        .map((t) => t.trim())
        .filter(Boolean);
      const updated = await updatePlatformConfiguration(accessToken, {
        ...form,
        prohibitedContentTerms,
      });
      setForm(toForm(updated));
      setTermsText(updated.prohibitedContentTerms.join(", "));
      setMeta({
        updatedAtUtc: updated.updatedAtUtc,
        updatedBy: updated.updatedByAdminUserId,
      });
      setSaved(true);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to save configuration.");
    } finally {
      setSaving(false);
    }
  }

  if (loading || !form) {
    return <LoadingBlock label="Loading platform configuration…" />;
  }

  return (
    <div className="stack-lg">
      {error ? <ErrorBanner message={error} onRetry={() => void load()} /> : null}
      {saved ? (
        <div className="live-banner" role="status">
          Configuration saved.
        </div>
      ) : null}

      <Panel
        title="Platform configuration"
        subtitle="Credit thresholds, instalment parameters, cancellation policy, and moderation terms"
      >
        <form className="config-form" onSubmit={onSubmit}>
          <fieldset>
            <legend>Credit</legend>
            <label>
              Balance warning threshold (%)
              <input
                type="number"
                min={1}
                max={100}
                value={form.creditBalanceWarningThresholdPercent}
                onChange={(e) =>
                  updateNumber("creditBalanceWarningThresholdPercent", e.target.value)
                }
                required
              />
            </label>
            <label>
              Default repayment due days
              <input
                type="number"
                min={1}
                value={form.creditDefaultRepaymentDueDays}
                onChange={(e) =>
                  updateNumber("creditDefaultRepaymentDueDays", e.target.value)
                }
                required
              />
            </label>
          </fieldset>

          <fieldset>
            <legend>Instalments</legend>
            <label>
              Minimum expense (minor units)
              <input
                type="number"
                min={0}
                value={form.instalmentMinimumExpenseMinorUnits}
                onChange={(e) =>
                  updateNumber("instalmentMinimumExpenseMinorUnits", e.target.value)
                }
                required
              />
            </label>
            <label>
              Late fee (minor units)
              <input
                type="number"
                min={0}
                value={form.instalmentLateFeeMinorUnits}
                onChange={(e) =>
                  updateNumber("instalmentLateFeeMinorUnits", e.target.value)
                }
                required
              />
            </label>
            <label>
              Max instalments
              <input
                type="number"
                min={1}
                value={form.instalmentMaxInstalments}
                onChange={(e) =>
                  updateNumber("instalmentMaxInstalments", e.target.value)
                }
                required
              />
            </label>
            <label>
              Reminder lead hours
              <input
                type="number"
                min={0}
                value={form.instalmentReminderLeadHours}
                onChange={(e) =>
                  updateNumber("instalmentReminderLeadHours", e.target.value)
                }
                required
              />
            </label>
            <label>
              Missed payment grace hours
              <input
                type="number"
                min={0}
                value={form.instalmentMissedPaymentGraceHours}
                onChange={(e) =>
                  updateNumber("instalmentMissedPaymentGraceHours", e.target.value)
                }
                required
              />
            </label>
          </fieldset>

          <fieldset>
            <legend>Cancellation & moderation</legend>
            <label>
              Early cancellation window (hours)
              <input
                type="number"
                min={0}
                value={form.earlyCancellationWindowHours}
                onChange={(e) =>
                  updateNumber("earlyCancellationWindowHours", e.target.value)
                }
                required
              />
            </label>
            <label>
              Late cancellation retention (%)
              <input
                type="number"
                min={0}
                max={100}
                step="0.01"
                value={form.defaultLateCancellationRetentionPercent}
                onChange={(e) =>
                  updateNumber(
                    "defaultLateCancellationRetentionPercent",
                    e.target.value,
                  )
                }
                required
              />
            </label>
            <label className="full-width">
              Prohibited content terms (comma-separated)
              <textarea
                rows={3}
                value={termsText}
                onChange={(e) => {
                  setTermsText(e.target.value);
                  setSaved(false);
                }}
              />
            </label>
          </fieldset>

          {meta ? (
            <p className="freshness">
              Last updated {formatDateTime(meta.updatedAtUtc)}
              {meta.updatedBy ? ` by ${meta.updatedBy}` : ""}
            </p>
          ) : null}

          <button type="submit" className="btn btn--primary" disabled={saving}>
            {saving ? "Saving…" : "Save configuration"}
          </button>
        </form>
      </Panel>
    </div>
  );
}
