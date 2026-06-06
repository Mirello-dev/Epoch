"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { useLocale, useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { updateProfile } from "@/lib/auth";
import { setLocaleCookie } from "@/lib/preferences";
import { useCurrentUser } from "@/hooks/useCurrentUser";
import { useThemeSync } from "@/hooks/useThemeSync";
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
  const queryClient = useQueryClient();
  const toast = useToast();
  // The currently active locale (browser/system default until the user picks).
  const locale = useLocale();
  // Theme is driven by next-themes so the navbar toggle and this selector stay
  // in sync; applyTheme also persists the choice to the profile.
  const { theme, applyTheme } = useThemeSync();

  const [language, setLanguage] = useState(locale);
  const [showOnLeaderboard, setShowOnLeaderboard] = useState(user.showOnLeaderboard);
  const [timeZone, setTimeZone] = useState(user.timeZone);
  const [mounted, setMounted] = useState(false);

  // The full IANA list straight from the browser; no need to ship our own.
  const timeZones = Intl.supportedValuesOf("timeZone");

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect -- read next-themes value only after hydration
    setMounted(true);
  }, []);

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

  async function handleVisibility(value: boolean) {
    setShowOnLeaderboard(value);
    await persist({ showOnLeaderboard: value });
  }

  async function handleTimeZone(value: string) {
    setTimeZone(value);
    await persist({ timeZone: value });
  }

  // Before hydration next-themes' value is unknown; fall back to the stored one.
  const themeValue = mounted ? theme ?? user.preferredTheme : user.preferredTheme;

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
        <select id="theme" className={SELECT_CLASS} value={themeValue} onChange={(e) => applyTheme(e.target.value)}>
          <option value="light">{t("themeLight")}</option>
          <option value="dark">{t("themeDark")}</option>
          <option value="system">{t("themeSystem")}</option>
        </select>
      </div>

      <div>
        <FieldLabel htmlFor="timezone">{t("timezone")}</FieldLabel>
        <select id="timezone" className={SELECT_CLASS} value={timeZone} onChange={(e) => handleTimeZone(e.target.value)}>
          {timeZones.map((tz) => (
            <option key={tz} value={tz}>
              {tz}
            </option>
          ))}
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
