"use client";

import { useTranslations } from "next-intl";
import { ApiRequestError } from "@/lib/api";

const KNOWN_CODES = new Set([
  "validation_failed",
  "email_already_exists",
  "invalid_credentials",
  "email_not_verified",
  "invalid_verification_code",
  "verification_code_expired",
  "rate_limited",
  "password_mismatch",
  "internal_error",
]);

export function useErrorText() {
  const tErrors = useTranslations("errors");
  const tCommon = useTranslations("common");

  return (error: unknown): string => {
    if (error instanceof ApiRequestError && KNOWN_CODES.has(error.code)) {
      return tErrors(error.code);
    }
    return tCommon("error");
  };
}
