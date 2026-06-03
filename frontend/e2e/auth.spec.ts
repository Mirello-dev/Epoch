import { test, expect } from "@playwright/test";
import { mockApi } from "./helpers";

test.describe("authentication", () => {
  test("signup then verify email lands on the dashboard", async ({ page }) => {
    await mockApi(page);

    await page.goto("/signup");
    await page.fill("#email", "tester@example.com");
    await page.fill("#password", "password123");
    await page.getByRole("button", { name: /sign up/i }).click();

    await expect(page).toHaveURL(/\/verify-email/);

    for (let i = 1; i <= 6; i++) {
      await page.getByLabel(`digit ${i}`).fill(String(i % 10));
    }

    await expect(page).toHaveURL(/\/dashboard/);
    await expect(page.getByRole("heading", { name: "Dashboard" })).toBeVisible();
  });

  test("login with an unverified account redirects to the code input", async ({ page }) => {
    await mockApi(page, {
      loginError: { code: "email_not_verified", message: "verify first", status: 403 },
    });

    await page.goto("/login");
    await page.fill("#email", "tester@example.com");
    await page.fill("#password", "password123");
    await page.getByRole("button", { name: /log in/i }).click();

    await expect(page).toHaveURL(/\/verify-email/);
  });

  test("unauthenticated access to dashboard redirects to login", async ({ page }) => {
    await mockApi(page);
    await page.goto("/dashboard");
    await expect(page).toHaveURL(/\/login/);
  });
});
