import { Suspense } from "react";
import { LabRadiologyUploadView } from "@/components/lab/radiology";
import { LoadingBlock } from "@/components/shared/ui";

export default function LabRadiologyPage() {
  return (
    <Suspense fallback={<LoadingBlock label="Loading upload form…" />}>
      <LabRadiologyUploadView />
    </Suspense>
  );
}
