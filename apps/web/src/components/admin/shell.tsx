"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useEffect, type ReactNode } from "react";
import { AppConfig } from "@/lib/config";
import { homePathForRole, useAuth } from "@/lib/auth/auth-context";
import { LoadingBlock } from "@/components/shared/ui";

const NAV = [
  { href: "/admin", label: "Overview" },
  { href: "/admin/users", label: "Users" },
  { href: "/admin/licenses", label: "Licenses" },
  { href: "/admin/disputes", label: "Disputes" },
  { href: "/admin/configuration", label: "Configuration" },
  { href: "/admin/analytics", label: "Analytics" },
] as const;

export function AdminShell({ children }: { children: ReactNode }) {
  const auth = useAuth();
  const router = useRouter();
  const pathname = usePathname();

  useEffect(() => {
    if (!auth.ready) return;
    if (!auth.isAuthenticated) {
      router.replace("/login");
      return;
    }
    if (auth.role !== "admin") {
      router.replace(homePathForRole(auth.role));
    }
  }, [auth.ready, auth.isAuthenticated, auth.role, router]);

  if (!auth.ready || !auth.isAuthenticated || auth.role !== "admin") {
    return (
      <div className="shell-loading">
        <LoadingBlock label="Loading admin panel…" />
      </div>
    );
  }

  return (
    <div className="doctor-shell admin-shell">
      <aside className="doctor-shell__aside" aria-label="Admin panel navigation">
        <div className="doctor-shell__brand">
          <p className="doctor-shell__product">HealthPlatform</p>
          <p className="doctor-shell__role">Admin Panel</p>
        </div>
        <nav className="doctor-shell__nav">
          {NAV.map((item) => {
            const active =
              item.href === "/admin"
                ? pathname === "/admin"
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
          <p className="doctor-shell__user">{auth.displayName ?? "Admin"}</p>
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
              n.href === "/admin"
                ? pathname === "/admin"
                : pathname.startsWith(n.href),
            )?.label ?? "Admin"}
          </h1>
        </header>
        <main className="doctor-shell__content">{children}</main>
      </div>
    </div>
  );
}
