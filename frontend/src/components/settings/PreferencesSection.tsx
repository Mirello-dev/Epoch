"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useTranslations } from "next-intl";
import { useTheme } from "next-themes";
import { useQueryClient } from "@tanstack/react-query";
import { updateProfile } from "@/lib/auth";
import { setLocaleCookie } from "@/lib/preferences";
import { useCurrentUser } from "@/hooks/useCurrentUser";
import { useToast } from "@/components/ui/Toast";
import SettingsSection, { FieldLabel } from "./SettingsSection";
import Switch from "@/components/ui/Switch";
import type { AuthUser } from "@/lib/types";

const SELECT_CLASS =
  "h-11 w-full max-w-sm border border-border bg-transparent px-3 text-sm text-fg outline-none";

export default function PreferencesSection() {
  const t = useTranslations("settings.preferences");
  const { data: user } = useCurrentUser();

  if (!user) {
    return <SettingsSection title={t("title")}><span className="text-secondary">…</span></SettingsSection>;
  }

  return <PreferencesForm user={user} />;
}

function PreferencesForm({ user }: { user: AuthUser }) {
  const t = useTranslations("settings.preferences");
  const router = useRouter();
  const { setTheme } = useTheme();
  const queryClient = useQueryClient();
  const toast = useToast();

  const [language, setLanguage] = useState(user.preferredLanguage);
  const [theme, setLocalTheme] = useState(user.preferredTheme);
  const [showOnLeaderboard, setShowOnLeaderboard] = useState(user.showOnLeaderboard);

  async function persist(body: Parameters<typeof updateProfile>[0]) {
    await updateProfile(body);
    await queryClient.invalidateQueries({ queryKey: ["currentUser"] });
    toast.success(t("saved"));
  }

  async function handleLanguage(value: string) {
    setLanguage(value);
    setLocaleCookie(value);
    await persist({ preferredLanguage: value });
    router.refresh();
  }

  async function handleTheme(value: string) {
    setLocalTheme(value);
    setTheme(value);
    await persist({ preferredTheme: value });
  }

  async function handleVisibility(value: boolean) {
    setShowOnLeaderboard(value);
    await persist({ showOnLeaderboard: value });
  }

  return (
    <SettingsSection title={t("title")}>
      <div>
        <FieldLabel htmlFor="language">{t("language")}</FieldLabel>
        <select id="language" className={SELECT_CLASS} value={language} onChange={(e) => handleLanguage(e.target.value)}>
          <option value="de">Deutsch</option>
          <option value="en">English</option>
        </select>
      </div>

      <div>
        <FieldLabel htmlFor="theme">{t("theme")}</FieldLabel>
        <select id="theme" className={SELECT_CLASS} value={theme} onChange={(e) => handleTheme(e.target.value)}>
          <option value="light">{t("themeLight")}</option>
          <option value="dark">{t("themeDark")}</option>
          <option value="system">{t("themeSystem")}</option>
        </select>
      </div>

      <div className="flex max-w-sm items-center justify-between gap-4">
        <label htmlFor="leaderboard" className="text-sm text-secondary">
          {t("leaderboardVisibility")}
        </label>
        <Switch
          id="leaderboard"
          checked={showOnLeaderboard}
          onCheckedChange={handleVisibility}
          label={t("leaderboardVisibility")}
        />
      </div>
    </SettingsSection>
  );
}
