import { type BrowserContext, type Page, type Route } from "@playwright/test";

export const TEST_USER = {
  id: "11111111-1111-1111-1111-111111111111",
  email: "tester@example.com",
  emailVerified: true,
  showOnLeaderboard: true,
  preferredLanguage: "en",
  preferredTheme: "light",
  timeZone: "UTC",
};

export const STATS_TODAY = {
  range: "today",
  totalSeconds: 7200,
  topProject: "epoch",
  topLanguage: "C#",
  topIde: "Rider",
  byProject: [
    { key: "epoch", totalSeconds: 5400 },
    { key: "website", totalSeconds: 1800 },
  ],
  byLanguage: [
    { key: "C#", totalSeconds: 4000 },
    { key: "TypeScript", totalSeconds: 3200 },
  ],
  byIde: [{ key: "Rider", totalSeconds: 7200 }],
  byOs: [{ key: "Linux", totalSeconds: 7200 }],
  series: [
    { bucket: "2026-06-03T09:00:00+00:00", project: "epoch", totalSeconds: 3600 },
    { bucket: "2026-06-03T10:00:00+00:00", project: "website", totalSeconds: 1800 },
  ],
};

export const STATS_7D = {
  ...STATS_TODAY,
  range: "7d",
  totalSeconds: 36000,
  topProject: "website",
  series: [
    { bucket: "2026-06-01T00:00:00+00:00", project: "website", totalSeconds: 12000 },
    { bucket: "2026-06-02T00:00:00+00:00", project: "epoch", totalSeconds: 24000 },
  ],
};

function json(route: Route, data: unknown, status = 200) {
  return route.fulfill({
    status,
    contentType: "application/json",
    body: JSON.stringify({ data, error: null }),
  });
}

function error(route: Route, code: string, message: string, status: number) {
  return route.fulfill({
    status,
    contentType: "application/json",
    body: JSON.stringify({ data: null, error: { code, message } }),
  });
}

export async function authenticate(context: BrowserContext) {
  await context.addCookies([
    {
      name: "epoch_access",
      value: "test-token",
      url: "http://localhost:3000",
      httpOnly: true,
    },
  ]);
}

interface MockOptions {
  loginError?: { code: string; message: string; status: number };
  apiKeys?: unknown[];
}

/** Installs default route handlers for every API endpoint the UI calls. */
export async function mockApi(page: Page, options: MockOptions = {}) {
  let apiKeys = options.apiKeys ?? [];

  await page.route("**/api/**", async (route) => {
    const request = route.request();
    const url = new URL(request.url());
    const path = url.pathname.replace(/^\/api/, "");
    const method = request.method();

    if (path === "/auth/signup" && method === "POST") {
      return json(route, { email: TEST_USER.email, emailVerified: false });
    }
    if (path === "/auth/verify-email" && method === "POST") {
      return route.fulfill({
        status: 200,
        headers: { "set-cookie": "epoch_access=test-token; Path=/; HttpOnly" },
        contentType: "application/json",
        body: JSON.stringify({ data: { user: TEST_USER }, error: null }),
      });
    }
    if (path === "/auth/resend-verification" && method === "POST") {
      return json(route, { message: "sent" });
    }
    if (path === "/auth/login" && method === "POST") {
      if (options.loginError) {
        return error(route, options.loginError.code, options.loginError.message, options.loginError.status);
      }
      return route.fulfill({
        status: 200,
        headers: { "set-cookie": "epoch_access=test-token; Path=/; HttpOnly" },
        contentType: "application/json",
        body: JSON.stringify({ data: { user: TEST_USER }, error: null }),
      });
    }
    if (path === "/auth/logout" && method === "POST") {
      return json(route, { message: "ok" });
    }
    if (path === "/auth/me" && method === "GET") {
      return json(route, TEST_USER);
    }
    if (path === "/auth/change-password" && method === "POST") {
      return json(route, { message: "changed" });
    }
    if (path === "/account" && method === "DELETE") {
      return json(route, { message: "deleted" });
    }
    if (path === "/dashboard/stats" && method === "GET") {
      const range = url.searchParams.get("range");
      return json(route, range === "7d" ? STATS_7D : STATS_TODAY);
    }
    if ((path === "/dashboard/leaderboard" || path === "/leaderboard") && method === "GET") {
      return json(route, {
        entries: [
          { anonymousRank: "User #0001", totalSeconds: 36000, isCurrentUser: true },
          { anonymousRank: "User #0002", totalSeconds: 18000, isCurrentUser: false },
        ],
      });
    }
    if (path === "/settings/api-keys" && method === "GET") {
      return json(route, apiKeys);
    }
    if (path === "/settings/api-keys" && method === "POST") {
      const created = {
        id: "key-1",
        name: "test-key",
        createdAt: new Date().toISOString(),
        expiresAt: null,
        key: "epoch_secretplaintextkey1234567890",
      };
      apiKeys = [
        { id: created.id, name: created.name, createdAt: created.createdAt, expiresAt: null, lastUsedAt: null },
      ];
      return json(route, created);
    }
    if (path.startsWith("/settings/api-keys/") && method === "DELETE") {
      apiKeys = [];
      return json(route, { message: "revoked" });
    }
    if (path === "/settings/profile" && method === "PATCH") {
      return json(route, TEST_USER);
    }
    if (path === "/export" && method === "GET") {
      const format = url.searchParams.get("format");
      return route.fulfill({
        status: 200,
        contentType: format === "csv" ? "text/csv" : "application/json",
        headers: { "content-disposition": `attachment; filename=epoch-export.${format}` },
        body: format === "csv" ? "date,project\n2026-06-03,epoch" : JSON.stringify([{ project: "epoch" }]),
      });
    }

    return json(route, {});
  });
}
