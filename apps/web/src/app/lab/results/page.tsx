import { Suspense } from "react";
import { LabResultUploadView } from "@/components/lab/results";
import { LoadingBlock } from "@/components/shared/ui";

export default function LabResultsPage() {
  return (
    <Suspense fallback={<LoadingBlock label="Loading upload form…" />}>
      <LabResultUploadView />
    </Suspense>
  );
}
