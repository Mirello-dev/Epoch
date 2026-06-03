import { test, expect } from "@playwright/test";
import { authenticate, mockApi } from "./helpers";

test.describe("export", () => {
  test.beforeEach(async ({ context, page }) => {
    await authenticate(context);
    await mockApi(page);
  });

  test("export as JSON triggers a download", async ({ page }) => {
    await page.goto("/settings");
    await page.getByRole("tab", { name: "Export" }).click();

    const downloadPromise = page.waitForEvent("download");
    await page.getByRole("button", { name: "Export as JSON" }).click();
    const download = await downloadPromise;
    expect(download.suggestedFilename()).toContain("json");
  });

  test("export as CSV triggers a download", async ({ page }) => {
    await page.goto("/settings");
    await page.getByRole("tab", { name: "Export" }).click();

    const downloadPromise = page.waitForEvent("download");
    await page.getByRole("button", { name: "Export as CSV" }).click();
    const download = await downloadPromise;
    expect(download.suggestedFilename()).toContain("csv");
  });
});

test.describe("leaderboard", () => {
  test("highlights the authenticated user's row", async ({ context, page }) => {
    await authenticate(context);
    await mockApi(page);

    await page.goto("/leaderboard");
    await expect(page.getByRole("heading", { name: "Leaderboard" })).toBeVisible();
    await expect(page.getByText("User #0001")).toBeVisible();
    await expect(page.getByText("You", { exact: true })).toBeVisible();
  });
});
