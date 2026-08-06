export type LoginApiResult =
  | "Authenticated"
  | "TwoFactorRequired"
  | "DeviceVerificationRequired";

export type LoginResponse = {
  result: LoginApiResult;
  accessToken: string | null;
  expiresInSeconds: number | null;
  mfaChallengeToken: string | null;
  mfaChallengeExpiresInSeconds: number | null;
  deviceChallengeToken: string | null;
  deviceChallengeExpiresInSeconds: number | null;
};

export type LoginOutcome =
  | { kind: "authenticated"; accessToken: string; displayName: string }
  | { kind: "mfaRequired"; mfaChallengeToken: string; displayName: string };
