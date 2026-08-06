import { AppConfig } from "@/lib/config";
import { apiJson } from "@/lib/api/client";
import type { LoginOutcome, LoginResponse } from "@/lib/types/auth";
import type { DashboardRole } from "@/lib/auth/auth-context";

function displayNameFromEmail(email: string, role: DashboardRole): string {
  const local = email.split("@")[0]?.trim();
  if (local && local.length > 0) return local;
  if (role === "pharmacy") return "Pharmacy";
  if (role === "admin") return "Admin";
  if (role === "labPartner") return "Lab Partner";
  return "Doctor";
}

export async function loginDashboardUser(
  email: string,
  password: string,
  role: DashboardRole,
): Promise<LoginOutcome> {
  if (AppConfig.useDemoData) {
    await delay(350);
    if (!email.trim() || !password) {
      throw new Error("Email and password are required.");
    }
    if (email.toLowerCase().includes("mfa")) {
      return {
        kind: "mfaRequired",
        mfaChallengeToken: "demo-mfa-challenge",
        displayName: displayNameFromEmail(email, role),
      };
    }
    return {
      kind: "authenticated",
      accessToken: `demo-${role}-token`,
      displayName: displayNameFromEmail(email, role),
    };
  }

  const body = await apiJson<LoginResponse>("/api/v1/auth/login", {
    method: "POST",
    body: {
      email,
      password,
      deviceFingerprint: AppConfig.deviceFingerprint,
    },
  });

  const displayName = displayNameFromEmail(email, role);

  if (body.result === "TwoFactorRequired") {
    if (!body.mfaChallengeToken) {
      throw new Error("MFA challenge token missing from login response.");
    }
    return {
      kind: "mfaRequired",
      mfaChallengeToken: body.mfaChallengeToken,
      displayName,
    };
  }

  if (!body.accessToken) {
    throw new Error("Login did not return an access token.");
  }

  return {
    kind: "authenticated",
    accessToken: body.accessToken,
    displayName,
  };
}

export async function completeDashboardMfa(
  mfaChallengeToken: string,
  twoFactorCode: string,
  displayName: string,
  role: DashboardRole,
  twoFactorProvider = "Authenticator",
): Promise<LoginOutcome> {
  if (AppConfig.useDemoData) {
    await delay(300);
    if (twoFactorCode.trim().length < 4) {
      throw new Error("Enter a valid MFA code.");
    }
    return {
      kind: "authenticated",
      accessToken: `demo-${role}-token`,
      displayName,
    };
  }

  const body = await apiJson<LoginResponse>("/api/v1/auth/login/mfa", {
    method: "POST",
    body: {
      mfaChallengeToken,
      twoFactorCode,
      twoFactorProvider,
      deviceFingerprint: AppConfig.deviceFingerprint,
    },
  });

  if (!body.accessToken) {
    throw new Error("MFA completion did not return an access token.");
  }

  return {
    kind: "authenticated",
    accessToken: body.accessToken,
    displayName,
  };
}

/** @deprecated Prefer loginDashboardUser */
export const loginDoctor = (email: string, password: string) =>
  loginDashboardUser(email, password, "doctor");

/** @deprecated Prefer completeDashboardMfa */
export const completeDoctorMfa = (
  mfaChallengeToken: string,
  twoFactorCode: string,
  displayName: string,
  twoFactorProvider = "Authenticator",
) =>
  completeDashboardMfa(
    mfaChallengeToken,
    twoFactorCode,
    displayName,
    "doctor",
    twoFactorProvider,
  );

function delay(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}
