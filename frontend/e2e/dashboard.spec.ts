import { test, expect } from "@playwright/test";
import { authenticate, mockApi } from "./helpers";

test.describe("dashboard", () => {
  test.beforeEach(async ({ context, page }) => {
    await authenticate(context);
    await mockApi(page);
  });

  test("shows aggregated stats for the default range", async ({ page }) => {
    await page.goto("/dashboard");
    await expect(page.getByRole("heading", { name: "Dashboard" })).toBeVisible();
    // 7200 seconds renders as 2h 0m.
    await expect(page.getByText("2h 0m").first()).toBeVisible();
    await expect(page.getByText("epoch").first()).toBeVisible();
  });

  test("switching range loads the matching dataset", async ({ page }) => {
    await page.goto("/dashboard");
    await page.getByRole("tab", { name: "Last 7 days" }).click();
    // 36000 seconds renders as 10h 0m for the 7d dataset.
    await expect(page.getByText("10h 0m").first()).toBeVisible();
  });
});
