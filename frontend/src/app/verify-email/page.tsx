"use client";

import { Suspense, useEffect, useRef, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { resendVerification, verifyEmail } from "@/lib/auth";
import { useErrorText } from "@/hooks/useErrorText";
import AuthCard from "@/components/AuthCard";
import Button from "@/components/ui/Button";

const LENGTH = 6;

function VerifyForm() {
  const t = useTranslations("auth");
  const router = useRouter();
  const params = useSearchParams();
  const queryClient = useQueryClient();
  const errorText = useErrorText();
  const email = params.get("email") ?? "";

  const [digits, setDigits] = useState<string[]>(Array(LENGTH).fill(""));
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [countdown, setCountdown] = useState(60);
  const inputs = useRef<Array<HTMLInputElement | null>>([]);

  useEffect(() => {
    if (countdown <= 0) return;
    const timer = setTimeout(() => setCountdown((c) => c - 1), 1000);
    return () => clearTimeout(timer);
  }, [countdown]);

  async function submit(code: string) {
    setError(null);
    setSubmitting(true);
    try {
      await verifyEmail(email, code);
      await queryClient.invalidateQueries({ queryKey: ["currentUser"] });
      router.push("/dashboard");
    } catch (err) {
      setError(errorText(err));
      setSubmitting(false);
    }
  }

  function handleChange(index: number, value: string) {
    const digit = value.replace(/\D/g, "").slice(-1);
    const next = [...digits];
    next[index] = digit;
    setDigits(next);

    if (digit && index < LENGTH - 1) {
      inputs.current[index + 1]?.focus();
    }

    const joined = next.join("");
    if (joined.length === LENGTH && next.every((d) => d !== "")) {
      void submit(joined);
    }
  }

  function handleKeyDown(index: number, event: React.KeyboardEvent<HTMLInputElement>) {
    if (event.key === "Backspace" && !digits[index] && index > 0) {
      inputs.current[index - 1]?.focus();
    }
  }

  async function handleResend() {
    if (countdown > 0) return;
    await resendVerification(email);
    setCountdown(60);
  }

  return (
    <AuthCard title={t("verifyTitle")}>
      <p className="mb-5 text-sm text-muted">{t("verifySubtitle")}</p>
      <div className="flex justify-between gap-2" role="group" aria-label="verification code">
        {digits.map((digit, index) => (
          <input
            key={index}
            ref={(el) => {
              inputs.current[index] = el;
            }}
            inputMode="numeric"
            maxLength={1}
            aria-label={`digit ${index + 1}`}
            suppressHydrationWarning
            value={digit}
            onChange={(e) => handleChange(index, e.target.value)}
            onKeyDown={(e) => handleKeyDown(index, e)}
            className="size-12 rounded-lg border border-border bg-card text-center text-lg font-semibold text-card-foreground outline-none focus-visible:border-primary focus-visible:ring-2 focus-visible:ring-primary/40"
          />
        ))}
      </div>
      {error && (
        <p role="alert" className="mt-4 text-sm text-danger">
          {error}
        </p>
      )}
      <Button
        type="button"
        className="mt-5 w-full"
        disabled={submitting || digits.some((d) => d === "")}
        onClick={() => submit(digits.join(""))}
      >
        {t("verifySubmit")}
      </Button>
      <button
        type="button"
        onClick={handleResend}
        disabled={countdown > 0}
        className="mt-4 min-h-11 w-full text-sm text-primary disabled:text-muted"
      >
        {countdown > 0 ? t("resendIn", { seconds: countdown }) : t("resend")}
      </button>
    </AuthCard>
  );
}

export default function VerifyEmailPage() {
  return (
    <Suspense>
      <VerifyForm />
    </Suspense>
  );
}
