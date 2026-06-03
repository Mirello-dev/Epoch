import { test, expect } from "@playwright/test";
import { authenticate, mockApi } from "./helpers";

test.describe("api keys", () => {
  test.beforeEach(async ({ context, page }) => {
    await authenticate(context);
    await mockApi(page);
  });

  test("create key shows it once and hides it after closing", async ({ page }) => {
    await page.goto("/settings");
    await page.getByRole("tab", { name: "API Keys" }).click();
    await page.getByRole("button", { name: "New API Key" }).click();

    await page.getByPlaceholder(/My laptop/i).fill("CI key");
    await page.getByRole("button", { name: "Create", exact: true }).click();

    const keyValue = page.getByTestId("api-key-value");
    await expect(keyValue).toBeVisible();
    await expect(keyValue).toContainText("epoch_");

    await page.getByRole("button", { name: "Close" }).click();
    await expect(page.getByTestId("api-key-value")).toHaveCount(0);
    await expect(page.getByText("epoch_secretplaintextkey1234567890")).toHaveCount(0);
  });

  test("revoke removes the key from the table", async ({ page }) => {
    await page.goto("/settings");
    await page.getByRole("tab", { name: "API Keys" }).click();
    await page.getByRole("button", { name: "New API Key" }).click();
    await page.getByPlaceholder(/My laptop/i).fill("CI key");
    await page.getByRole("button", { name: "Create", exact: true }).click();
    await page.getByRole("button", { name: "Close" }).click();

    await expect(page.getByText("test-key")).toBeVisible();
    await page.getByRole("button", { name: "Revoke" }).click();
    await expect(page.getByText("test-key")).toHaveCount(0);
  });
});
