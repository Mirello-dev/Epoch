export const LOCALE_COOKIE = "NEXT_LOCALE";

/** Persists the chosen UI locale in a cookie the server reads on next render. */
export function setLocaleCookie(locale: string) {
  const oneYear = 60 * 60 * 24 * 365;
  document.cookie = `${LOCALE_COOKIE}=${locale}; path=/; max-age=${oneYear}; samesite=lax`;
}
