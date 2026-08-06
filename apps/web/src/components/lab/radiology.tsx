"use client";

import { useMemo, useState, type FormEvent } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useAuth } from "@/lib/auth/auth-context";
import { AppConfig } from "@/lib/config";
import { uploadRadiologyReport } from "@/lib/api/lab-dashboard";
import {
  ErrorBanner,
  Panel,
} from "@/components/shared/ui";

export function LabRadiologyUploadView() {
  const { labPartnerCode } = useAuth();
  const searchParams = useSearchParams();
  const router = useRouter();
  const code = labPartnerCode ?? AppConfig.defaultLabPartnerCode;

  const initialRef = useMemo(
    () => searchParams.get("ref") ?? "",
    [searchParams],
  );

  const [orderRef, setOrderRef] = useState(initialRef);
  const [reportFile, setReportFile] = useState<File | null>(null);
  const [imagingFiles, setImagingFiles] = useState<File[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  async function onSubmit(event: FormEvent) {
    event.preventDefault();
    if (!reportFile) {
      setError("Choose a radiology report file.");
      return;
    }
    if (imagingFiles.length === 0) {
      setError("Add at least one imaging file.");
      return;
    }
    setBusy(true);
    setError(null);
    setSuccess(null);
    try {
      const result = await uploadRadiologyReport({
        labPartnerCode: code,
        labPartnerOrderReference: orderRef.trim(),
        reportFile,
        imagingFiles,
      });
      setSuccess(
        `Radiology report accepted (${result.radiologyReportId}) with ${result.imagingFileCount} imaging file(s).`,
      );
      setReportFile(null);
      setImagingFiles([]);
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
        title="Radiology report upload"
        subtitle={`POST /api/v1/labs/webhooks/radiology/${code}`}
      >
        <form className="config-form" onSubmit={onSubmit}>
          <fieldset>
            <legend>Order & files</legend>
            <label>
              Partner order reference
              <input
                value={orderRef}
                onChange={(e) => setOrderRef(e.target.value)}
                required
                placeholder="LIS-2026-1003"
              />
            </label>
            <label className="full-width">
              Report file
              <input
                type="file"
                accept=".pdf,.txt,application/pdf,image/*"
                onChange={(e) => setReportFile(e.target.files?.[0] ?? null)}
                required
              />
            </label>
            <label className="full-width">
              Imaging files
              <input
                type="file"
                multiple
                accept="image/*,.dcm,application/dicom,.pdf"
                onChange={(e) =>
                  setImagingFiles(e.target.files ? [...e.target.files] : [])
                }
                required
              />
            </label>
            {imagingFiles.length > 0 ? (
              <p className="muted-line full-width">
                {imagingFiles.length} imaging file(s) selected:{" "}
                {imagingFiles.map((f) => f.name).join(", ")}
              </p>
            ) : null}
          </fieldset>
          <button type="submit" className="btn btn--primary" disabled={busy}>
            {busy ? "Uploading…" : "Upload radiology report"}
          </button>
        </form>
      </Panel>
    </div>
  );
}
