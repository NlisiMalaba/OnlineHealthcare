"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useEffect, type ReactNode } from "react";
import { AppConfig } from "@/lib/config";
import { homePathForRole, useAuth } from "@/lib/auth/auth-context";
import { LoadingBlock } from "@/components/shared/ui";

const NAV = [
  { href: "/lab", label: "Overview" },
  { href: "/lab/orders", label: "Order queue" },
  { href: "/lab/results", label: "Result upload" },
  { href: "/lab/radiology", label: "Radiology upload" },
] as const;

export function LabShell({ children }: { children: ReactNode }) {
  const auth = useAuth();
  const router = useRouter();
  const pathname = usePathname();

  useEffect(() => {
    if (!auth.ready) return;
    if (!auth.isAuthenticated) {
      router.replace("/login");
      return;
    }
    if (auth.role !== "labPartner") {
      router.replace(homePathForRole(auth.role));
    }
  }, [auth.ready, auth.isAuthenticated, auth.role, router]);

  if (!auth.ready || !auth.isAuthenticated || auth.role !== "labPartner") {
    return (
      <div className="shell-loading">
        <LoadingBlock label="Loading lab partner dashboard…" />
      </div>
    );
  }

  return (
    <div className="doctor-shell lab-shell">
      <aside className="doctor-shell__aside" aria-label="Lab partner navigation">
        <div className="doctor-shell__brand">
          <p className="doctor-shell__product">HealthPlatform</p>
          <p className="doctor-shell__role">Lab Partner Dashboard</p>
        </div>
        <nav className="doctor-shell__nav">
          {NAV.map((item) => {
            const active =
              item.href === "/lab"
                ? pathname === "/lab"
                : pathname.startsWith(item.href);
            return (
              <Link
                key={item.href}
                href={item.href}
                className={`doctor-shell__nav-link${active ? " is-active" : ""}`}
                aria-current={active ? "page" : undefined}
              >
                {item.label}
              </Link>
            );
          })}
        </nav>
        <div className="doctor-shell__footer">
          {AppConfig.useDemoData ? (
            <p className="doctor-shell__demo">Demo data mode</p>
          ) : null}
          <p className="doctor-shell__user">
            {auth.displayName ?? "Lab Partner"}
          </p>
          <p className="muted-line">
            Code: {auth.labPartnerCode ?? AppConfig.defaultLabPartnerCode}
          </p>
          <button
            type="button"
            className="btn btn--ghost btn--block"
            onClick={() => {
              auth.signOut();
              router.replace("/login");
            }}
          >
            Sign out
          </button>
        </div>
      </aside>
      <div className="doctor-shell__main">
        <header className="doctor-shell__top">
          <h1 className="doctor-shell__page-title">
            {NAV.find((n) =>
              n.href === "/lab"
                ? pathname === "/lab"
                : pathname.startsWith(n.href),
            )?.label ?? "Lab"}
          </h1>
        </header>
        <main className="doctor-shell__content">{children}</main>
      </div>
    </div>
  );
}
