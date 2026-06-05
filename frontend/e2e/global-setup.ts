import { chromium, type FullConfig } from "@playwright/test";

// Warm the public routes once so the Next dev server has compiled and the client
// bundles are ready before tests run. This removes first-compile hydration races
// (e.g. typing into the verification inputs before the page is interactive).
export default async function globalSetup(config: FullConfig) {
  const baseURL = config.projects[0]?.use?.baseURL ?? "http://localhost:3000";
  const browser = await chromium.launch();
  const page = await browser.newPage();

  for (const path of ["/login", "/signup", "/verify-email"]) {
    await page.goto(`${baseURL}${path}`, { waitUntil: "load" }).catch(() => {});
  }

  await browser.close();
}
