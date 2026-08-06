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

const TOKEN_KEY = "hp_doctor_access_token";
const NAME_KEY = "hp_doctor_display_name";

type AuthState = {
  accessToken: string | null;
  displayName: string | null;
  ready: boolean;
  isAuthenticated: boolean;
  signIn: (accessToken: string, displayName: string) => void;
  signOut: () => void;
};

const AuthContext = createContext<AuthState | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [accessToken, setAccessToken] = useState<string | null>(null);
  const [displayName, setDisplayName] = useState<string | null>(null);
  const [ready, setReady] = useState(false);

  useEffect(() => {
    try {
      setAccessToken(localStorage.getItem(TOKEN_KEY));
      setDisplayName(localStorage.getItem(NAME_KEY));
    } finally {
      setReady(true);
    }
  }, []);

  const signIn = useCallback((token: string, name: string) => {
    localStorage.setItem(TOKEN_KEY, token);
    localStorage.setItem(NAME_KEY, name);
    setAccessToken(token);
    setDisplayName(name);
  }, []);

  const signOut = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(NAME_KEY);
    setAccessToken(null);
    setDisplayName(null);
  }, []);

  const value = useMemo<AuthState>(
    () => ({
      accessToken,
      displayName,
      ready,
      isAuthenticated: Boolean(accessToken),
      signIn,
      signOut,
    }),
    [accessToken, displayName, ready, signIn, signOut],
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
