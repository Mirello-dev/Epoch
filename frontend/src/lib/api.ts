import type { ApiResponse } from "./types";

// Single source of truth for the API location. Defaults to the same-origin
// /api proxy so the JWT cookie stays first-party; never hardcode URLs elsewhere.
export const API_BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "/api";

export class ApiRequestError extends Error {
  constructor(
    public code: string,
    message: string,
    public status: number,
  ) {
    super(message);
    this.name = "ApiRequestError";
  }
}

interface RequestOptions {
  method?: string;
  body?: unknown;
  signal?: AbortSignal;
}

export async function apiFetch<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    method: options.method ?? "GET",
    credentials: "include",
    headers: options.body ? { "Content-Type": "application/json" } : undefined,
    body: options.body ? JSON.stringify(options.body) : undefined,
    signal: options.signal,
  });

  let envelope: ApiResponse<T> | null = null;
  try {
    envelope = (await response.json()) as ApiResponse<T>;
  } catch {
    envelope = null;
  }

  if (!response.ok || envelope?.error) {
    const error = envelope?.error;
    throw new ApiRequestError(
      error?.code ?? "internal_error",
      error?.message ?? response.statusText,
      response.status,
    );
  }

  return envelope?.data as T;
}

export function apiDownloadUrl(path: string): string {
  return `${API_BASE_URL}${path}`;
}

// Multipart upload helper. Unlike apiFetch it sends FormData (no JSON
// Content-Type, so the browser sets the multipart boundary) while sharing the
// same auth cookie and {data,error} envelope handling.
export async function apiUpload<T>(path: string, form: FormData, signal?: AbortSignal): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    method: "POST",
    credentials: "include",
    body: form,
    signal,
  });

  let envelope: ApiResponse<T> | null = null;
  try {
    envelope = (await response.json()) as ApiResponse<T>;
  } catch {
    envelope = null;
  }

  if (!response.ok || envelope?.error) {
    const error = envelope?.error;
    throw new ApiRequestError(
      error?.code ?? "internal_error",
      error?.message ?? response.statusText,
      response.status,
    );
  }

  return envelope?.data as T;
}
