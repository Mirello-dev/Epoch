"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useTranslations } from "next-intl";
import { useTheme } from "next-themes";
import { useQueryClient } from "@tanstack/react-query";
import { updateProfile } from "@/lib/auth";
import { setLocaleCookie } from "@/lib/preferences";
import { useCurrentUser } from "@/hooks/useCurrentUser";
import { Card, FieldLabel } from "@/components/ui/Card";
import Switch from "@/components/ui/Switch";
import type { AuthUser } from "@/lib/types";

export default function PreferencesTab() {
  const { data: user } = useCurrentUser();
  const tLoading = useTranslations("common");

  if (!user) {
    return (
      <Card>
        <p className="text-sm text-muted">{tLoading("loading")}</p>
      </Card>
    );
  }

  return <PreferencesForm user={user} />;
}

function PreferencesForm({ user }: { user: AuthUser }) {
  const t = useTranslations("settings.preferences");
  const router = useRouter();
  const { setTheme } = useTheme();
  const queryClient = useQueryClient();

  const [language, setLanguage] = useState(user.preferredLanguage);
  const [theme, setLocalTheme] = useState(user.preferredTheme);
  const [showOnLeaderboard, setShowOnLeaderboard] = useState(user.showOnLeaderboard);
  const [saved, setSaved] = useState(false);

  async function persist(body: {
    showOnLeaderboard?: boolean;
    preferredLanguage?: string;
    preferredTheme?: string;
  }) {
    setSaved(false);
    await updateProfile(body);
    await queryClient.invalidateQueries({ queryKey: ["currentUser"] });
    setSaved(true);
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

  const selectClass =
    "min-h-11 w-full rounded-lg border border-border bg-card px-3 text-sm text-card-foreground";

  return (
    <Card>
      <h2 className="mb-4 text-base font-semibold text-foreground">{t("title")}</h2>
      <div className="space-y-5">
        <div>
          <FieldLabel htmlFor="language">{t("language")}</FieldLabel>
          <select
            id="language"
            className={selectClass}
            value={language}
            onChange={(e) => handleLanguage(e.target.value)}
          >
            <option value="de">Deutsch</option>
            <option value="en">English</option>
          </select>
        </div>

        <div>
          <FieldLabel htmlFor="theme">{t("theme")}</FieldLabel>
          <select
            id="theme"
            className={selectClass}
            value={theme}
            onChange={(e) => handleTheme(e.target.value)}
          >
            <option value="light">{t("themeLight")}</option>
            <option value="dark">{t("themeDark")}</option>
            <option value="system">{t("themeSystem")}</option>
          </select>
        </div>

        <div className="flex items-center justify-between gap-4">
          <FieldLabel htmlFor="leaderboard" className="mb-0">
            {t("leaderboardVisibility")}
          </FieldLabel>
          <Switch
            id="leaderboard"
            checked={showOnLeaderboard}
            onCheckedChange={handleVisibility}
            label={t("leaderboardVisibility")}
          />
        </div>

        {saved && <p className="text-sm text-primary">{t("saved")}</p>}
      </div>
    </Card>
  );
}
