import { AppConfig } from "@/lib/config";
import { ApiError, parseApiError } from "@/lib/api/errors";

export type ApiRequestOptions = {
  method?: string;
  body?: unknown;
  accessToken?: string | null;
  query?: Record<string, string | undefined | null>;
  accept?: string;
};

function buildUrl(path: string, query?: ApiRequestOptions["query"]): string {
  const url = new URL(
    path.startsWith("http") ? path : `${AppConfig.apiBaseUrl}${path}`,
  );
  if (query) {
    for (const [key, value] of Object.entries(query)) {
      if (value != null && value !== "") {
        url.searchParams.set(key, value);
      }
    }
  }
  return url.toString();
}

export async function apiFetch(
  path: string,
  options: ApiRequestOptions = {},
): Promise<Response> {
  const headers: Record<string, string> = {
    Accept: options.accept ?? "application/json",
  };

  if (options.body !== undefined) {
    headers["Content-Type"] = "application/json";
  }
  if (options.accessToken) {
    headers.Authorization = `Bearer ${options.accessToken}`;
  }

  const response = await fetch(buildUrl(path, options.query), {
    method: options.method ?? (options.body !== undefined ? "POST" : "GET"),
    headers,
    body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
  });

  return response;
}

export async function apiJson<T>(
  path: string,
  options: ApiRequestOptions = {},
): Promise<T> {
  const response = await apiFetch(path, options);
  const text = await response.text();
  if (!response.ok) {
    throw parseApiError(response.status, text);
  }
  if (!text) {
    return {} as T;
  }
  return JSON.parse(text) as T;
}

export async function apiBlob(
  path: string,
  options: ApiRequestOptions = {},
): Promise<{ blob: Blob; fileName: string }> {
  const response = await apiFetch(path, {
    ...options,
    accept: options.accept ?? "text/csv",
  });
  if (!response.ok) {
    const text = await response.text();
    throw parseApiError(response.status, text);
  }
  const disposition = response.headers.get("Content-Disposition") ?? "";
  const match = /filename\*?=(?:UTF-8''|")?([^\";]+)/i.exec(disposition);
  const fileName = match
    ? decodeURIComponent(match[1].replace(/"/g, ""))
    : "export.csv";
  const blob = await response.blob();
  return { blob, fileName };
}

export async function apiFormJson<T>(
  path: string,
  formData: FormData,
  options: Omit<ApiRequestOptions, "body"> = {},
): Promise<T> {
  const headers: Record<string, string> = {
    Accept: options.accept ?? "application/json",
  };
  if (options.accessToken) {
    headers.Authorization = `Bearer ${options.accessToken}`;
  }

  const response = await fetch(buildUrl(path, options.query), {
    method: options.method ?? "POST",
    headers,
    body: formData,
  });

  const text = await response.text();
  if (!response.ok) {
    throw parseApiError(response.status, text);
  }
  if (!text) {
    return {} as T;
  }
  return JSON.parse(text) as T;
}

export function ensureAuthenticated(token: string | null | undefined): string {
  if (!token) {
    throw new ApiError("You must sign in to continue.", 401, "UNAUTHORIZED");
  }
  return token;
}
