"use client";

import { Suspense, useState } from "react";
import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useTranslations } from "next-intl";
import { useTheme } from "next-themes";
import { useQueryClient } from "@tanstack/react-query";
import { login } from "@/lib/auth";
import { ApiRequestError } from "@/lib/api";
import { setLocaleCookie } from "@/lib/preferences";
import { useErrorText } from "@/hooks/useErrorText";
import AuthCard from "@/components/AuthCard";
import Button from "@/components/ui/Button";
import Input from "@/components/ui/Input";
import { FieldLabel } from "@/components/ui/Card";

function LoginForm() {
  const t = useTranslations("auth");
  const tNav = useTranslations("nav");
  const router = useRouter();
  const params = useSearchParams();
  const { setTheme } = useTheme();
  const queryClient = useQueryClient();
  const errorText = useErrorText();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      const { user } = await login(email, password);
      setTheme(user.preferredTheme);
      setLocaleCookie(user.preferredLanguage);
      await queryClient.invalidateQueries({ queryKey: ["currentUser"] });
      router.push(params.get("redirect") ?? "/dashboard");
    } catch (err) {
      if (err instanceof ApiRequestError && err.code === "email_not_verified") {
        router.push(`/verify-email?email=${encodeURIComponent(email)}`);
        return;
      }
      setError(errorText(err));
      setSubmitting(false);
    }
  }

  return (
    <AuthCard title={t("loginTitle")}>
      <form onSubmit={handleSubmit} className="space-y-4" noValidate>
        <div>
          <FieldLabel htmlFor="email">{t("emailLabel")}</FieldLabel>
          <Input
            id="email"
            type="email"
            autoComplete="email"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </div>
        <div>
          <FieldLabel htmlFor="password">{t("passwordLabel")}</FieldLabel>
          <Input
            id="password"
            type="password"
            autoComplete="current-password"
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </div>
        {error && (
          <p role="alert" className="text-sm text-danger">
            {error}
          </p>
        )}
        <Button type="submit" className="w-full" disabled={submitting}>
          {t("loginSubmit")}
        </Button>
      </form>
      <p className="mt-4 text-center text-sm text-muted">
        {t("loginNoAccount")}{" "}
        <Link href="/signup" className="font-medium text-primary">
          {tNav("signup")}
        </Link>
      </p>
    </AuthCard>
  );
}

export default function LoginPage() {
  return (
    <Suspense>
      <LoginForm />
    </Suspense>
  );
}
