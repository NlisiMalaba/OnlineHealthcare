import { AppConfig } from "@/lib/config";
import { apiJson } from "@/lib/api/client";
import type { LoginOutcome, LoginResponse } from "@/lib/types/auth";

function displayNameFromEmail(email: string): string {
  const local = email.split("@")[0]?.trim();
  return local && local.length > 0 ? local : "Doctor";
}

export async function loginDoctor(
  email: string,
  password: string,
): Promise<LoginOutcome> {
  if (AppConfig.useDemoData) {
    await delay(350);
    if (!email.trim() || !password) {
      throw new Error("Email and password are required.");
    }
    // Simulate MFA for emails containing "mfa"
    if (email.toLowerCase().includes("mfa")) {
      return {
        kind: "mfaRequired",
        mfaChallengeToken: "demo-mfa-challenge",
        displayName: displayNameFromEmail(email),
      };
    }
    return {
      kind: "authenticated",
      accessToken: "demo-doctor-token",
      displayName: displayNameFromEmail(email),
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

  const displayName = displayNameFromEmail(email);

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

export async function completeDoctorMfa(
  mfaChallengeToken: string,
  twoFactorCode: string,
  displayName: string,
  twoFactorProvider = "Authenticator",
): Promise<LoginOutcome> {
  if (AppConfig.useDemoData) {
    await delay(300);
    if (twoFactorCode.trim().length < 4) {
      throw new Error("Enter a valid MFA code.");
    }
    return {
      kind: "authenticated",
      accessToken: "demo-doctor-token",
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

function delay(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}
