"use client";

import { useTranslations } from "next-intl";
import AppShell from "@/components/AppShell";
import AccountSection from "@/components/settings/AccountSection";
import ApiKeysSection from "@/components/settings/ApiKeysSection";
import PreferencesSection from "@/components/settings/PreferencesSection";
import ExportSection from "@/components/settings/ExportSection";
import ImportSection from "@/components/settings/ImportSection";
import DangerZoneSection from "@/components/settings/DangerZoneSection";

export default function SettingsPage() {
  const t = useTranslations("settings");

  return (
    <AppShell>
      <div className="flex max-w-3xl flex-col gap-16">
        <h1 className="text-lg font-medium text-fg">{t("title")}</h1>
        <AccountSection />
        <ApiKeysSection />
        <PreferencesSection />
        <ExportSection />
        <ImportSection />
        <DangerZoneSection />
      </div>
    </AppShell>
  );
}
