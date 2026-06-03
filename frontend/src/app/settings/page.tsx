"use client";

import * as Tabs from "@radix-ui/react-tabs";
import { useTranslations } from "next-intl";
import AccountTab from "@/components/settings/AccountTab";
import ApiKeysTab from "@/components/settings/ApiKeysTab";
import PreferencesTab from "@/components/settings/PreferencesTab";
import ExportTab from "@/components/settings/ExportTab";

export default function SettingsPage() {
  const t = useTranslations("settings");

  const tabs = [
    { value: "account", label: t("tabs.account"), content: <AccountTab /> },
    { value: "apiKeys", label: t("tabs.apiKeys"), content: <ApiKeysTab /> },
    { value: "preferences", label: t("tabs.preferences"), content: <PreferencesTab /> },
    { value: "export", label: t("tabs.export"), content: <ExportTab /> },
  ];

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold text-foreground">{t("title")}</h1>

      <Tabs.Root defaultValue="account">
        <Tabs.List className="flex flex-wrap gap-1 border-b border-border" aria-label={t("title")}>
          {tabs.map((tab) => (
            <Tabs.Trigger
              key={tab.value}
              value={tab.value}
              className="min-h-11 border-b-2 border-transparent px-4 text-sm font-medium text-muted transition data-[state=active]:border-primary data-[state=active]:text-foreground"
            >
              {tab.label}
            </Tabs.Trigger>
          ))}
        </Tabs.List>
        {tabs.map((tab) => (
          <Tabs.Content key={tab.value} value={tab.value} className="pt-6">
            {tab.content}
          </Tabs.Content>
        ))}
      </Tabs.Root>
    </div>
  );
}
