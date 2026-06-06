"use client";

import { Suspense, useEffect, useRef, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { resendVerification, verifyEmail } from "@/lib/auth";
import { useErrorText } from "@/hooks/useErrorText";
import AuthCard from "@/components/AuthCard";
import Button from "@/components/ui/Button";
import { useToast } from "@/components/ui/Toast";

const LENGTH = 6;

function VerifyForm() {
  const t = useTranslations("auth");
  const router = useRouter();
  const params = useSearchParams();
  const queryClient = useQueryClient();
  const errorText = useErrorText();
  const toast = useToast();
  const email = params.get("email") ?? "";

  const [digits, setDigits] = useState<string[]>(Array(LENGTH).fill(""));
  const [submitting, setSubmitting] = useState(false);
  const [countdown, setCountdown] = useState(60);
  const inputs = useRef<Array<HTMLInputElement | null>>([]);
  const autoSubmitted = useRef(false);

  useEffect(() => {
    if (countdown <= 0) return;
    const timer = setTimeout(() => setCountdown((c) => c - 1), 1000);
    return () => clearTimeout(timer);
  }, [countdown]);

  async function submit(code: string) {
    setSubmitting(true);
    try {
      await verifyEmail(email, code);
      await queryClient.invalidateQueries({ queryKey: ["currentUser"] });
      router.push("/dashboard");
    } catch (err) {
      toast.error(errorText(err));
      autoSubmitted.current = false;
      setSubmitting(false);
    }
  }

  function handleChange(index: number, value: string) {
    const digit = value.replace(/\D/g, "").slice(-1);

    // Use the functional updater so rapid (programmatic) entry accumulates from
    // the latest committed state rather than a stale closure, then auto-submit
    // exactly once when all six digits are present.
    setDigits((prev) => {
      const next = [...prev];
      next[index] = digit;
      if (!autoSubmitted.current && next.every((d) => d !== "")) {
        autoSubmitted.current = true;
        const joined = next.join("");
        queueMicrotask(() => void submit(joined));
      }
      return next;
    });

    if (digit && index < LENGTH - 1) {
      inputs.current[index + 1]?.focus();
    }
  }

  function handleKeyDown(index: number, event: React.KeyboardEvent<HTMLInputElement>) {
    if (event.key === "Backspace" && !digits[index] && index > 0) {
      inputs.current[index - 1]?.focus();
    }
  }

  // Distribute a pasted code across the boxes instead of dropping all but the
  // last digit into the focused input.
  function handlePaste(event: React.ClipboardEvent<HTMLInputElement>) {
    event.preventDefault();
    const pasted = event.clipboardData.getData("text").replace(/\D/g, "").slice(0, LENGTH);
    if (!pasted) return;

    const next = Array(LENGTH).fill("");
    for (let i = 0; i < pasted.length; i++) next[i] = pasted[i];
    setDigits(next);
    inputs.current[Math.min(pasted.length, LENGTH - 1)]?.focus();

    if (pasted.length === LENGTH && !autoSubmitted.current) {
      autoSubmitted.current = true;
      void submit(pasted);
    }
  }

  async function handleResend() {
    if (countdown > 0) return;
    await resendVerification(email);
    setCountdown(60);
  }

  return (
    <AuthCard description={t("verifySubtitle")}>
      <form
        onSubmit={(e) => {
          e.preventDefault();
          submit(digits.join(""));
        }}
        className="flex flex-col gap-6"
      >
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
              onPaste={handlePaste}
              className="size-12 border border-border bg-element text-center font-mono text-lg text-fg outline-none focus-visible:border-accent"
            />
          ))}
        </div>
        <div className="flex flex-col items-start gap-2">
          <Button
            type="submit"
            text={t("verifySubmit")}
            keyName="enter"
            disabled={submitting || digits.some((d) => d === "")}
          />
          <button
            type="button"
            onClick={handleResend}
            disabled={countdown > 0}
            className="min-h-11 text-sm text-secondary transition-colors hover:text-fg disabled:text-muted disabled:hover:text-muted"
          >
            {countdown > 0 ? t("resendIn", { seconds: countdown }) : t("resend")}
          </button>
        </div>
      </form>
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
