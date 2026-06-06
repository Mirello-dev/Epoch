export interface ApiError {
  code: string;
  message: string;
}

export interface ApiResponse<T> {
  data: T | null;
  error: ApiError | null;
}

export interface AuthUser {
  id: string;
  email: string;
  emailVerified: boolean;
  showOnLeaderboard: boolean;
  preferredLanguage: string;
  preferredTheme: string;
  timeZone: string;
}

export interface LoginResponse {
  user: AuthUser;
}

export interface SignupResponse {
  email: string;
  emailVerified: boolean;
}

export interface BreakdownItem {
  key: string;
  totalSeconds: number;
}

export interface HourlySeriesPoint {
  bucket: string;
  project: string;
  totalSeconds: number;
}

export interface DashboardStats {
  range: string;
  totalSeconds: number;
  topProject: string | null;
  topLanguage: string | null;
  topIde: string | null;
  byProject: BreakdownItem[];
  byLanguage: BreakdownItem[];
  byIde: BreakdownItem[];
  byOs: BreakdownItem[];
  series: HourlySeriesPoint[];
}

export interface LeaderboardItem {
  anonymousRank: string;
  totalSeconds: number;
  isCurrentUser: boolean;
}

export interface LeaderboardResponse {
  entries: LeaderboardItem[];
}

export interface ApiKey {
  id: string;
  name: string;
  createdAt: string;
  expiresAt: string | null;
  lastUsedAt: string | null;
}

export interface CreatedApiKey {
  id: string;
  name: string;
  createdAt: string;
  expiresAt: string | null;
  key: string;
}

export type DashboardRange = "today" | "yesterday" | "7d" | "90d" | "all";

export interface ImportProvider {
  id: string;
  name: string;
  sourceType: "file" | "api";
  acceptedFormats: string[];
}

export interface ImportProvidersResponse {
  providers: ImportProvider[];
}

export interface ImportResult {
  parsed: number;
  imported: number;
  skipped: number;
  warnings: string[];
}
