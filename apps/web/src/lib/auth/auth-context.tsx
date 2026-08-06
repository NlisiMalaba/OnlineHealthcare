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

export type DashboardRole = "doctor" | "pharmacy" | "admin";

type AuthState = {
  accessToken: string | null;
  displayName: string | null;
  role: DashboardRole | null;
  ready: boolean;
  isAuthenticated: boolean;
  signIn: (accessToken: string, displayName: string, role: DashboardRole) => void;
  signOut: () => void;
};

const AuthContext = createContext<AuthState | null>(null);

function parseRole(value: string | null): DashboardRole | null {
  if (value === "doctor" || value === "pharmacy" || value === "admin") return value;
  return null;
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [accessToken, setAccessToken] = useState<string | null>(null);
  const [displayName, setDisplayName] = useState<string | null>(null);
  const [role, setRole] = useState<DashboardRole | null>(null);
  const [ready, setReady] = useState(false);

  useEffect(() => {
    try {
      setAccessToken(localStorage.getItem(TOKEN_KEY));
      setDisplayName(localStorage.getItem(NAME_KEY));
      setRole(parseRole(localStorage.getItem(ROLE_KEY)));
    } finally {
      setReady(true);
    }
  }, []);

  const signIn = useCallback(
    (token: string, name: string, nextRole: DashboardRole) => {
      localStorage.setItem(TOKEN_KEY, token);
      localStorage.setItem(NAME_KEY, name);
      localStorage.setItem(ROLE_KEY, nextRole);
      setAccessToken(token);
      setDisplayName(name);
      setRole(nextRole);
    },
    [],
  );

  const signOut = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(NAME_KEY);
    localStorage.removeItem(ROLE_KEY);
    setAccessToken(null);
    setDisplayName(null);
    setRole(null);
  }, []);

  const value = useMemo<AuthState>(
    () => ({
      accessToken,
      displayName,
      role,
      ready,
      isAuthenticated: Boolean(accessToken),
      signIn,
      signOut,
    }),
    [accessToken, displayName, role, ready, signIn, signOut],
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
  if (role === "doctor") return "/doctor";
  return "/login";
}
