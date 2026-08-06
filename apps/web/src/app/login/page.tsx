"use client";

import { useEffect, useState, type FormEvent } from "react";
import { useRouter } from "next/navigation";
import {
  completeDashboardMfa,
  loginDashboardUser,
} from "@/lib/api/auth";
import {
  homePathForRole,
  useAuth,
  type DashboardRole,
} from "@/lib/auth/auth-context";
import { AppConfig } from "@/lib/config";
import { ErrorBanner } from "@/components/shared/ui";

const ROLE_DEFAULTS: Record<
  DashboardRole,
  { email: string; displayName: string }
> = {
  admin: { email: "ops.admin@example.com", displayName: "Admin" },
  pharmacy: {
    email: "harare.pharmacy@example.com",
    displayName: "Pharmacy",
  },
  doctor: { email: "tendai.doctor@example.com", displayName: "Doctor" },
  labPartner: {
    email: "diagnolab@example.com",
    displayName: "Lab Partner",
  },
};

const ROLE_ORDER: DashboardRole[] = [
  "labPartner",
  "admin",
  "pharmacy",
  "doctor",
];

export default function LoginPage() {
  const auth = useAuth();
  const router = useRouter();
  const [role, setRole] = useState<DashboardRole>("labPartner");
  const [email, setEmail] = useState(ROLE_DEFAULTS.labPartner.email);
  const [password, setPassword] = useState("Password1!");
  const [labPartnerCode, setLabPartnerCode] = useState(
    AppConfig.defaultLabPartnerCode,
  );
  const [mfaCode, setMfaCode] = useState("");
  const [awaitingMfa, setAwaitingMfa] = useState(false);
  const [mfaChallengeToken, setMfaChallengeToken] = useState<string | null>(null);
  const [displayName, setDisplayName] = useState(
    ROLE_DEFAULTS.labPartner.displayName,
  );
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (auth.ready && auth.isAuthenticated) {
      router.replace(homePathForRole(auth.role));
    }
  }, [auth.ready, auth.isAuthenticated, auth.role, router]);

  useEffect(() => {
    const defaults = ROLE_DEFAULTS[role];
    setEmail(defaults.email);
    setDisplayName(defaults.displayName);
  }, [role]);

  function finishSignIn(accessToken: string, name: string) {
    auth.signIn(accessToken, name, role, {
      labPartnerCode:
        role === "labPartner" ? labPartnerCode : undefined,
    });
    router.replace(homePathForRole(role));
  }

  async function onSubmit(event: FormEvent) {
    event.preventDefault();
    setBusy(true);
    setError(null);
    try {
      if (awaitingMfa) {
        if (!mfaChallengeToken) {
          throw new Error("MFA challenge is missing. Sign in again.");
        }
        const outcome = await completeDashboardMfa(
          mfaChallengeToken,
          mfaCode,
          displayName,
          role,
        );
        if (outcome.kind !== "authenticated") {
          throw new Error("Unexpected MFA response.");
        }
        finishSignIn(outcome.accessToken, outcome.displayName);
        return;
      }

      const outcome = await loginDashboardUser(email.trim(), password, role);
      if (outcome.kind === "mfaRequired") {
        setAwaitingMfa(true);
        setMfaChallengeToken(outcome.mfaChallengeToken);
        setDisplayName(outcome.displayName);
        return;
      }

      finishSignIn(outcome.accessToken, outcome.displayName);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Sign-in failed.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="auth-page">
      <div className="auth-card">
        <p className="auth-card__brand">HealthPlatform</p>
        <p className="auth-card__lead">
          Sign in to a doctor, pharmacy, lab partner, or admin dashboard.
        </p>

        {error ? <ErrorBanner message={error} /> : null}

        <form className="auth-form" onSubmit={onSubmit}>
          {!awaitingMfa ? (
            <>
              <fieldset className="role-toggle role-toggle--4">
                <legend className="sr-only">Dashboard role</legend>
                {ROLE_ORDER.map((value) => (
                  <label key={value} className={role === value ? "is-active" : ""}>
                    <input
                      type="radio"
                      name="role"
                      value={value}
                      checked={role === value}
                      onChange={() => setRole(value)}
                    />
                    {value === "labPartner"
                      ? "Lab"
                      : value[0]!.toUpperCase() + value.slice(1)}
                  </label>
                ))}
              </fieldset>
              <label>
                Email
                <input
                  type="email"
                  autoComplete="username"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  required
                />
              </label>
              <label>
                Password
                <input
                  type="password"
                  autoComplete="current-password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                />
              </label>
              {role === "labPartner" ? (
                <label>
                  Lab partner code
                  <input
                    type="text"
                    value={labPartnerCode}
                    onChange={(e) => setLabPartnerCode(e.target.value)}
                    required
                    aria-describedby="lab-code-hint"
                  />
                </label>
              ) : null}
            </>
          ) : (
            <label>
              MFA code
              <input
                type="text"
                inputMode="numeric"
                autoComplete="one-time-code"
                value={mfaCode}
                onChange={(e) => setMfaCode(e.target.value)}
                required
                aria-describedby="mfa-hint"
              />
            </label>
          )}

          <div className="auth-form__actions">
            <button type="submit" className="btn btn--primary" disabled={busy}>
              {busy ? "Please wait…" : awaitingMfa ? "Verify MFA" : "Sign in"}
            </button>
            {awaitingMfa ? (
              <button
                type="button"
                className="btn btn--ghost"
                onClick={() => {
                  setAwaitingMfa(false);
                  setMfaChallengeToken(null);
                  setMfaCode("");
                }}
              >
                Back
              </button>
            ) : null}
          </div>
        </form>

        <p className="auth-hint" id="mfa-hint">
          {AppConfig.useDemoData
            ? "Demo mode is on — any credentials work. Use an email containing “mfa” to exercise MFA."
            : `API: ${AppConfig.apiBaseUrl}`}
        </p>
        {role === "labPartner" ? (
          <p className="auth-hint" id="lab-code-hint">
            Partner code is used for result and radiology webhook uploads.
          </p>
        ) : null}
      </div>
    </div>
  );
}
