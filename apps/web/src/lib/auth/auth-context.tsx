"use client";

import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";

const TOKEN_KEY = "hp_dashboard_access_token";
const NAME_KEY = "hp_dashboard_display_name";
const ROLE_KEY = "hp_dashboard_role";

export type DashboardRole = "doctor" | "pharmacy" | "admin" | "labPartner";

type AuthState = {
  accessToken: string | null;
  displayName: string | null;
  role: DashboardRole | null;
  labPartnerCode: string | null;
  ready: boolean;
  isAuthenticated: boolean;
  signIn: (
    accessToken: string,
    displayName: string,
    role: DashboardRole,
    options?: { labPartnerCode?: string },
  ) => void;
  signOut: () => void;
};

const AuthContext = createContext<AuthState | null>(null);

const LAB_CODE_KEY = "hp_dashboard_lab_partner_code";

function parseRole(value: string | null): DashboardRole | null {
  if (
    value === "doctor" ||
    value === "pharmacy" ||
    value === "admin" ||
    value === "labPartner"
  ) {
    return value;
  }
  return null;
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [accessToken, setAccessToken] = useState<string | null>(null);
  const [displayName, setDisplayName] = useState<string | null>(null);
  const [role, setRole] = useState<DashboardRole | null>(null);
  const [labPartnerCode, setLabPartnerCode] = useState<string | null>(null);
  const [ready, setReady] = useState(false);

  useEffect(() => {
    try {
      setAccessToken(localStorage.getItem(TOKEN_KEY));
      setDisplayName(localStorage.getItem(NAME_KEY));
      setRole(parseRole(localStorage.getItem(ROLE_KEY)));
      setLabPartnerCode(localStorage.getItem(LAB_CODE_KEY));
    } finally {
      setReady(true);
    }
  }, []);

  const signIn = useCallback(
    (
      token: string,
      name: string,
      nextRole: DashboardRole,
      options?: { labPartnerCode?: string },
    ) => {
      localStorage.setItem(TOKEN_KEY, token);
      localStorage.setItem(NAME_KEY, name);
      localStorage.setItem(ROLE_KEY, nextRole);
      setAccessToken(token);
      setDisplayName(name);
      setRole(nextRole);
      if (nextRole === "labPartner") {
        const code = options?.labPartnerCode?.trim() || "HARARE-LAB";
        localStorage.setItem(LAB_CODE_KEY, code);
        setLabPartnerCode(code);
      } else {
        localStorage.removeItem(LAB_CODE_KEY);
        setLabPartnerCode(null);
      }
    },
    [],
  );

  const signOut = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(NAME_KEY);
    localStorage.removeItem(ROLE_KEY);
    localStorage.removeItem(LAB_CODE_KEY);
    setAccessToken(null);
    setDisplayName(null);
    setRole(null);
    setLabPartnerCode(null);
  }, []);

  const value = useMemo<AuthState>(
    () => ({
      accessToken,
      displayName,
      role,
      labPartnerCode,
      ready,
      isAuthenticated: Boolean(accessToken),
      signIn,
      signOut,
    }),
    [accessToken, displayName, role, labPartnerCode, ready, signIn, signOut],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthState {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error("useAuth must be used within AuthProvider");
  }
  return ctx;
}

export function homePathForRole(role: DashboardRole | null): string {
  if (role === "admin") return "/admin";
  if (role === "pharmacy") return "/pharmacy";
  if (role === "labPartner") return "/lab";
  if (role === "doctor") return "/doctor";
  return "/login";
}
