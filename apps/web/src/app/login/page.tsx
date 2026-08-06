"use client";

import { useEffect, useState, type FormEvent } from "react";
import { useRouter } from "next/navigation";
import { completeDoctorMfa, loginDoctor } from "@/lib/api/auth";
import { useAuth } from "@/lib/auth/auth-context";
import { AppConfig } from "@/lib/config";
import { ErrorBanner } from "@/components/doctor/ui";

export default function LoginPage() {
  const auth = useAuth();
  const router = useRouter();
  const [email, setEmail] = useState("tendai.doctor@example.com");
  const [password, setPassword] = useState("Password1!");
  const [mfaCode, setMfaCode] = useState("");
  const [awaitingMfa, setAwaitingMfa] = useState(false);
  const [mfaChallengeToken, setMfaChallengeToken] = useState<string | null>(null);
  const [displayName, setDisplayName] = useState("Doctor");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (auth.ready && auth.isAuthenticated) {
      router.replace("/doctor");
    }
  }, [auth.ready, auth.isAuthenticated, router]);

  async function onSubmit(event: FormEvent) {
    event.preventDefault();
    setBusy(true);
    setError(null);
    try {
      if (awaitingMfa) {
        if (!mfaChallengeToken) {
          throw new Error("MFA challenge is missing. Sign in again.");
        }
        const outcome = await completeDoctorMfa(
          mfaChallengeToken,
          mfaCode,
          displayName,
        );
        if (outcome.kind !== "authenticated") {
          throw new Error("Unexpected MFA response.");
        }
        auth.signIn(outcome.accessToken, outcome.displayName);
        router.replace("/doctor");
        return;
      }

      const outcome = await loginDoctor(email.trim(), password);
      if (outcome.kind === "mfaRequired") {
        setAwaitingMfa(true);
        setMfaChallengeToken(outcome.mfaChallengeToken);
        setDisplayName(outcome.displayName);
        return;
      }

      auth.signIn(outcome.accessToken, outcome.displayName);
      router.replace("/doctor");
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
          Sign in to the doctor dashboard to manage appointments, patients, and
          practice analytics.
        </p>

        {error ? <ErrorBanner message={error} /> : null}

        <form className="auth-form" onSubmit={onSubmit}>
          {!awaitingMfa ? (
            <>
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
              {busy
                ? "Please wait…"
                : awaitingMfa
                  ? "Verify MFA"
                  : "Sign in"}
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
            ? "Demo mode is on — any credentials work. Use an email containing “mfa” to exercise the MFA step."
            : `API: ${AppConfig.apiBaseUrl}`}
        </p>
      </div>
    </div>
  );
}
