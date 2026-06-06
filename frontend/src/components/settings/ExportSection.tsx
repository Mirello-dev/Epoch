"use client";

import { useTranslations } from "next-intl";
import { apiDownloadUrl } from "@/lib/api";
import SettingsSection from "./SettingsSection";
import Button from "@/components/ui/Button";

export default function ExportSection() {
  const t = useTranslations("settings.export");

  function download(format: "json" | "csv", dataset?: "heartbeats") {
    // Navigating to the streaming endpoint triggers a download while still
    // sending the auth cookie.
    const query = dataset ? `?format=${format}&dataset=${dataset}` : `?format=${format}`;
    window.location.href = apiDownloadUrl(`/export${query}`);
  }

  return (
    <SettingsSection title={t("title")}>
      <p className="text-sm text-secondary">{t("description")}</p>
      <div className="flex flex-wrap gap-6">
        <Button text={t("json")} keyName="j" onClick={() => download("json")} />
        <Button text={t("csv")} keyName="c" onClick={() => download("csv")} />
      </div>
      <p className="text-sm text-secondary">{t("backupDescription")}</p>
      <div className="flex flex-wrap gap-6">
        <Button text={t("backupJson")} onClick={() => download("json", "heartbeats")} />
        <Button text={t("backupCsv")} onClick={() => download("csv", "heartbeats")} />
      </div>
    </SettingsSection>
  );
}
