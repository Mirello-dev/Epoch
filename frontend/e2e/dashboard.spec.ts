import { test, expect } from "@playwright/test";
import { authenticate, mockApi } from "./helpers";

test.describe("dashboard", () => {
  test.beforeEach(async ({ context, page }) => {
    await authenticate(context);
    await mockApi(page);
  });

  test("shows aggregated stats for the default range", async ({ page }) => {
    await page.goto("/dashboard");
    // 7200 seconds renders as 2h 0m in the bottom bar.
    await expect(page.getByText("2h 0m").first()).toBeVisible();
    await expect(page.getByText("epoch").first()).toBeVisible();
  });

  test("switching range via the selector loads the matching dataset", async ({ page }) => {
    await page.goto("/dashboard");
    await expect(page.getByText("2h 0m").first()).toBeVisible();

    await page.getByRole("button", { name: "Today" }).click();
    await page.getByRole("menuitem", { name: "Last 7 days" }).click();

    // 36000 seconds renders as 10h 0m for the 7d dataset.
    await expect(page.getByText("10h 0m")).toBeVisible();
  });

  test("opening a section's details shows the full list", async ({ page }) => {
    await page.goto("/dashboard");
    await expect(page.getByText("epoch").first()).toBeVisible();

    await page.getByRole("button", { name: /Details/ }).first().click();
    await expect(page.getByRole("dialog")).toBeVisible();
  });
});
