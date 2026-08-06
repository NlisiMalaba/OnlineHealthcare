"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { homePathForRole, useAuth } from "@/lib/auth/auth-context";
import { LoadingBlock } from "@/components/shared/ui";

export default function HomePage() {
  const auth = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (!auth.ready) return;
    router.replace(homePathForRole(auth.isAuthenticated ? auth.role : null));
  }, [auth.ready, auth.isAuthenticated, auth.role, router]);

  return (
    <div className="home-redirect">
      <LoadingBlock label="Opening dashboard…" />
    </div>
  );
}
