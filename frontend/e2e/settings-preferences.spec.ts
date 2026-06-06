import { test, expect } from "@playwright/test";
import { authenticate, mockApi } from "./helpers";

test.describe("preferences", () => {
  test.beforeEach(async ({ context, page }) => {
    await authenticate(context);
    await mockApi(page);
  });

  test("language switch DE to EN updates a heading", async ({ page }) => {
    await page.goto("/settings");

    await page.selectOption("#language", "de");
    await expect(page.getByRole("heading", { name: "Einstellungen" })).toBeVisible();

    await page.selectOption("#language", "en");
    await expect(page.getByRole("heading", { name: "Settings" })).toBeVisible();
  });

  test("theme switch toggles the dark class on the root element", async ({ page }) => {
    await page.goto("/settings");

    await page.selectOption("#theme", "dark");
    await expect(page.locator("html")).toHaveClass(/dark/);

    await page.selectOption("#theme", "light");
    await expect(page.locator("html")).not.toHaveClass(/dark/);
  });

  test("navbar theme toggle also updates the preferences selector", async ({ page }) => {
    await page.goto("/settings");
    await page.selectOption("#theme", "light");
    await expect(page.locator("#theme")).toHaveValue("light");

    await page.getByRole("button", { name: "Toggle theme" }).click();

    await expect(page.locator("html")).toHaveClass(/dark/);
    await expect(page.locator("#theme")).toHaveValue("dark");
  });

  test("leaderboard visibility toggle is interactive", async ({ page }) => {
    await page.goto("/settings");

    const toggle = page.getByRole("switch");
    await expect(toggle).toHaveAttribute("data-state", "checked");
    await toggle.click();
    await expect(toggle).toHaveAttribute("data-state", "unchecked");
  });
});
