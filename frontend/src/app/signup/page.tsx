"use client";

import { useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useTranslations } from "next-intl";
import { Mail, KeyRound } from "lucide-react";
import { signup } from "@/lib/auth";
import { useErrorText } from "@/hooks/useErrorText";
import AuthCard from "@/components/AuthCard";
import Button from "@/components/ui/Button";
import Input from "@/components/ui/Input";
import { useToast } from "@/components/ui/Toast";

export default function SignupPage() {
  const t = useTranslations("auth");
  const router = useRouter();
  const errorText = useErrorText();
  const toast = useToast();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    setSubmitting(true);
    try {
      await signup(email, password);
      router.push(`/verify-email?email=${encodeURIComponent(email)}`);
    } catch (err) {
      toast.error(errorText(err));
      setSubmitting(false);
    }
  }

  return (
    <AuthCard
      description={
        <>
          {t("signupDescription")}{" "}
          <Link href="/login" className="text-fg underline">
            {t("loginLink")}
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
          autoComplete="new-password"
          required
          minLength={8}
          icon={<KeyRound size={16} />}
          aria-label={t("passwordLabel")}
          placeholder={t("passwordLabel")}
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
        <div className="mt-2">
          <Button type="submit" text={t("signupSubmit")} keyName="enter" disabled={submitting} />
        </div>
      </form>
    </AuthCard>
  );
}
