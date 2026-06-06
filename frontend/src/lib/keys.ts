import { apiFetch } from "./api";
import type { ApiKey, CreatedApiKey, DashboardStats, LeaderboardResponse, DashboardRange } from "./types";

export function fetchDashboardStats(range: DashboardRange, signal?: AbortSignal): Promise<DashboardStats> {
  return apiFetch<DashboardStats>(`/dashboard/stats?range=${range}`, { signal });
}

export async function fetchLeaderboard(): Promise<LeaderboardResponse> {
  // Prefer the authenticated endpoint so the caller's own row is highlighted;
  // fall back to the public one for anonymous visitors.
  try {
    return await apiFetch<LeaderboardResponse>("/dashboard/leaderboard");
  } catch {
    return apiFetch<LeaderboardResponse>("/leaderboard");
  }
}

export function fetchApiKeys(): Promise<ApiKey[]> {
  return apiFetch<ApiKey[]>("/settings/api-keys");
}

export function createApiKey(name: string, expiresAt: string | null): Promise<CreatedApiKey> {
  return apiFetch<CreatedApiKey>("/settings/api-keys", {
    method: "POST",
    body: { name, expiresAt },
  });
}

export function revokeApiKey(id: string): Promise<unknown> {
  return apiFetch(`/settings/api-keys/${id}`, { method: "DELETE" });
}
