"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { changePassword, logout } from "@/lib/auth";
import { useCurrentUser } from "@/hooks/useCurrentUser";
import { useErrorText } from "@/hooks/useErrorText";
import { useToast } from "@/components/ui/Toast";
import SettingsSection, { FieldLabel } from "./SettingsSection";
import Input from "@/components/ui/Input";
import Button from "@/components/ui/Button";

export default function AccountSection() {
  const t = useTranslations("settings.account");
  const tAuth = useTranslations("auth");
  const router = useRouter();
  const queryClient = useQueryClient();
  const errorText = useErrorText();
  const toast = useToast();
  const { data: user } = useCurrentUser();

  const [current, setCurrent] = useState("");
  const [next, setNext] = useState("");
  const [confirm, setConfirm] = useState("");

  async function handleChangePassword(event: React.FormEvent) {
    event.preventDefault();
    if (next !== confirm) {
      toast.error(tAuth("passwordsDoNotMatch"));
      return;
    }
    try {
      await changePassword(current, next);
      toast.success(t("passwordChanged"));
      setCurrent("");
      setNext("");
      setConfirm("");
    } catch (err) {
      toast.error(errorText(err));
    }
  }

  async function handleLogout() {
    await logout();
    queryClient.clear();
    router.push("/login");
  }

  const rows: Array<[string, string]> = [
    [t("userId"), user?.id ?? "—"],
    [t("email"), user?.email ?? "—"],
    [t("leaderboard"), user ? (user.showOnLeaderboard ? t("yes") : t("no")) : "—"],
  ];

  return (
    <SettingsSection title={t("title")}>
      <div className="grid grid-cols-[auto_1fr] gap-x-6 gap-y-1 text-sm">
        {rows.map(([key, value]) => (
          <div key={key} className="contents">
            <span className="text-secondary">{key}</span>
            <span className="truncate font-mono text-fg">{value}</span>
          </div>
        ))}
      </div>

      <form onSubmit={handleChangePassword} className="flex max-w-sm flex-col gap-3">
        <div>
          <FieldLabel htmlFor="current-password">{tAuth("currentPasswordLabel")}</FieldLabel>
          <Input
            id="current-password"
            type="password"
            autoComplete="current-password"
            required
            value={current}
            onChange={(e) => setCurrent(e.target.value)}
          />
        </div>
        <div>
          <FieldLabel htmlFor="new-password">{tAuth("newPasswordLabel")}</FieldLabel>
          <Input
            id="new-password"
            type="password"
            autoComplete="new-password"
            required
            minLength={8}
            value={next}
            onChange={(e) => setNext(e.target.value)}
          />
        </div>
        <div>
          <FieldLabel htmlFor="confirm-password">{tAuth("confirmPasswordLabel")}</FieldLabel>
          <Input
            id="confirm-password"
            type="password"
            autoComplete="new-password"
            required
            value={confirm}
            onChange={(e) => setConfirm(e.target.value)}
          />
        </div>
        <div className="flex gap-6">
          <Button type="submit" text={t("changePasswordSubmit")} keyName="p" />
          <Button text={tAuth("logout")} keyName="Alt+L" onClick={handleLogout} />
        </div>
      </form>
    </SettingsSection>
  );
}
