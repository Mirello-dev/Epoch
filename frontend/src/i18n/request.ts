import { cookies, headers } from "next/headers";
import { getRequestConfig } from "next-intl/server";

export const LOCALE_COOKIE = "NEXT_LOCALE";
const SUPPORTED = ["en", "de"] as const;
type Locale = (typeof SUPPORTED)[number];

function isSupported(value: string | undefined): value is Locale {
  return value !== undefined && (SUPPORTED as readonly string[]).includes(value);
}

async function resolveLocale(): Promise<Locale> {
  const cookieStore = await cookies();
  const fromCookie = cookieStore.get(LOCALE_COOKIE)?.value;
  if (isSupported(fromCookie)) {
    return fromCookie;
  }

  // Fall back to the browser's preferred language for unauthenticated visitors.
  const headerStore = await headers();
  const acceptLanguage = headerStore.get("accept-language") ?? "";
  return acceptLanguage.toLowerCase().startsWith("de") ? "de" : "en";
}

export default getRequestConfig(async () => {
  const locale = await resolveLocale();
  return {
    locale,
    // Fixed time zone so server and client render identical markup for any
    // locale-formatted values, avoiding hydration mismatches.
    timeZone: "UTC",
    messages: (await import(`../../messages/${locale}.json`)).default,
  };
});
