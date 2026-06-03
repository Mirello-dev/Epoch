import { test, expect } from "@playwright/test";
import { authenticate, mockApi } from "./helpers";

test.describe("account settings", () => {
  test.beforeEach(async ({ context, page }) => {
    await authenticate(context);
    await mockApi(page);
  });

  test("change password shows a success message", async ({ page }) => {
    await page.goto("/settings");
    await page.fill("#current-password", "password123");
    await page.fill("#new-password", "newpassword456");
    await page.fill("#confirm-password", "newpassword456");
    await page.getByRole("button", { name: "Update password" }).click();
    await expect(page.getByText("Password updated")).toBeVisible();
  });

  test("delete account requires password confirmation in a modal", async ({ page }) => {
    await page.goto("/settings");
    await page.getByRole("button", { name: "Delete account" }).first().click();

    const dialog = page.getByRole("dialog");
    await expect(dialog).toBeVisible();
    await dialog.getByLabel("Password").fill("password123");
    await dialog.getByRole("button", { name: "Delete my account" }).click();

    await expect(page).toHaveURL(/\/login/);
  });
});
