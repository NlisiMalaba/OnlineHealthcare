"use client";

import { useMemo, useState, type FormEvent } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useAuth } from "@/lib/auth/auth-context";
import { AppConfig } from "@/lib/config";
import { uploadLabResult } from "@/lib/api/lab-dashboard";
import {
  ErrorBanner,
  Panel,
} from "@/components/shared/ui";

export function LabResultUploadView() {
  const { labPartnerCode } = useAuth();
  const searchParams = useSearchParams();
  const router = useRouter();
  const code = labPartnerCode ?? AppConfig.defaultLabPartnerCode;

  const initialRef = useMemo(
    () => searchParams.get("ref") ?? "",
    [searchParams],
  );
  const initialTest = useMemo(
    () => searchParams.get("test") ?? "",
    [searchParams],
  );

  const [orderRef, setOrderRef] = useState(initialRef);
  const [testCode, setTestCode] = useState(initialTest);
  const [isCritical, setIsCritical] = useState(false);
  const [file, setFile] = useState<File | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  async function onSubmit(event: FormEvent) {
    event.preventDefault();
    if (!file) {
      setError("Choose a result file to upload.");
      return;
    }
    setBusy(true);
    setError(null);
    setSuccess(null);
    try {
      const result = await uploadLabResult({
        labPartnerCode: code,
        labPartnerOrderReference: orderRef.trim(),
        testCode: testCode.trim(),
        isCritical,
        resultFile: file,
      });
      setSuccess(
        `Result accepted (${result.labResultId}). Stored as ${result.storageKey}.`,
      );
      setFile(null);
      if (AppConfig.useDemoData) {
        window.setTimeout(() => router.push("/lab/orders"), 900);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : "Upload failed.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="stack-lg">
      {error ? <ErrorBanner message={error} /> : null}
      {success ? (
        <div className="live-banner" role="status">
          {success}
        </div>
      ) : null}

      <Panel
        title="Lab result upload"
        subtitle={`POST /api/v1/labs/webhooks/results/${code}`}
      >
        <form className="config-form" onSubmit={onSubmit}>
          <fieldset>
            <legend>Order details</legend>
            <label>
              Partner order reference
              <input
                value={orderRef}
                onChange={(e) => setOrderRef(e.target.value)}
                required
                placeholder="LIS-2026-1001"
              />
            </label>
            <label>
              Test code
              <input
                value={testCode}
                onChange={(e) => setTestCode(e.target.value)}
                required
                placeholder="CBC"
              />
            </label>
            <label className="checkbox-field">
              <input
                type="checkbox"
                checked={isCritical}
                onChange={(e) => setIsCritical(e.target.checked)}
              />
              Mark as critical value
            </label>
            <label className="full-width">
              Result file
              <input
                type="file"
                accept=".pdf,.txt,.csv,.json,image/*,application/pdf"
                onChange={(e) => setFile(e.target.files?.[0] ?? null)}
                required
              />
            </label>
          </fieldset>
          <button type="submit" className="btn btn--primary" disabled={busy}>
            {busy ? "Uploading…" : "Upload result"}
          </button>
        </form>
      </Panel>
    </div>
  );
}
