"use client";

import { Suspense, useState } from "react";
import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useTranslations } from "next-intl";
import { useTheme } from "next-themes";
import { useQueryClient } from "@tanstack/react-query";
import { Mail, KeyRound } from "lucide-react";
import { login } from "@/lib/auth";
import { ApiRequestError } from "@/lib/api";
import { useErrorText } from "@/hooks/useErrorText";
import AuthCard from "@/components/AuthCard";
import Button from "@/components/ui/Button";
import Input from "@/components/ui/Input";
import { useToast } from "@/components/ui/Toast";

function safeRedirect(target: string | null): string {
  if (target && target.startsWith("/") && !target.startsWith("//")) {
    return target;
  }
  return "/dashboard";
}

function LoginForm() {
  const t = useTranslations("auth");
  const router = useRouter();
  const params = useSearchParams();
  const { setTheme } = useTheme();
  const queryClient = useQueryClient();
  const errorText = useErrorText();
  const toast = useToast();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    setSubmitting(true);
    try {
      const { user } = await login(email, password);
      setTheme(user.preferredTheme);
      // Language follows the browser/system locale by default; it is only
      // pinned once the user explicitly chooses one in preferences.
      await queryClient.invalidateQueries({ queryKey: ["currentUser"] });
      router.push(safeRedirect(params.get("redirect")));
    } catch (err) {
      if (err instanceof ApiRequestError && err.code === "email_not_verified") {
        router.push(`/verify-email?email=${encodeURIComponent(email)}`);
        return;
      }
      toast.error(errorText(err));
      setSubmitting(false);
    }
  }

  return (
    <AuthCard
      description={
        <>
          {t("loginDescription")}{" "}
          <Link href="/signup" className="text-fg underline">
            {t("registerLink")}
          </Link>
        </>
      }
    >
      <form onSubmit={handleSubmit} className="flex flex-col gap-2" noValidate>
        <Input
          id="email"
          type="email"
          autoComplete="email"
          required
          icon={<Mail size={16} />}
          aria-label={t("emailLabel")}
          placeholder={t("emailLabel")}
          value={email}
          onChange={(e) => setEmail(e.target.value)}
        />
        <Input
          id="password"
          type="password"
          autoComplete="current-password"
          required
          icon={<KeyRound size={16} />}
          aria-label={t("passwordLabel")}
          placeholder={t("passwordLabel")}
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
        <div className="mt-2">
          <Button type="submit" text={t("loginSubmit")} keyName="enter" disabled={submitting} />
        </div>
      </form>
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
