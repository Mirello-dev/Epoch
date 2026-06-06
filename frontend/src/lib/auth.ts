import { apiFetch } from "./api";
import type { AuthUser, LoginResponse, SignupResponse } from "./types";

export function signup(email: string, password: string): Promise<SignupResponse> {
  return apiFetch<SignupResponse>("/auth/signup", { method: "POST", body: { email, password } });
}

export function verifyEmail(email: string, code: string): Promise<LoginResponse> {
  return apiFetch<LoginResponse>("/auth/verify-email", { method: "POST", body: { email, code } });
}

export function resendVerification(email: string): Promise<unknown> {
  return apiFetch("/auth/resend-verification", { method: "POST", body: { email } });
}

export function login(email: string, password: string): Promise<LoginResponse> {
  return apiFetch<LoginResponse>("/auth/login", { method: "POST", body: { email, password } });
}

export function logout(): Promise<unknown> {
  return apiFetch("/auth/logout", { method: "POST" });
}

export function getCurrentUser(): Promise<AuthUser> {
  return apiFetch<AuthUser>("/auth/me");
}

export function changePassword(currentPassword: string, newPassword: string): Promise<unknown> {
  return apiFetch("/auth/change-password", {
    method: "POST",
    body: { currentPassword, newPassword },
  });
}

export function updateProfile(body: {
  showOnLeaderboard?: boolean;
  preferredLanguage?: string;
  preferredTheme?: string;
  timeZone?: string;
}): Promise<AuthUser> {
  return apiFetch<AuthUser>("/settings/profile", { method: "PATCH", body });
}

export function deleteAccount(password: string): Promise<unknown> {
  return apiFetch("/account", { method: "DELETE", body: { password } });
}
