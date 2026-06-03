"use client";

import { useTranslations } from "next-intl";
import { apiDownloadUrl } from "@/lib/api";
import { Card } from "@/components/ui/Card";

export default function ExportTab() {
  const t = useTranslations("settings.export");

  function download(format: "json" | "csv") {
    // Navigating to the streaming endpoint triggers a browser download while
    // still sending the auth cookie.
    window.location.href = apiDownloadUrl(`/export?format=${format}`);
  }

  return (
    <Card>
      <h2 className="mb-2 text-base font-semibold text-foreground">{t("title")}</h2>
      <p className="mb-4 text-sm text-muted">{t("description")}</p>
      <div className="flex flex-wrap gap-3">
        <button
          type="button"
          onClick={() => download("json")}
          className="inline-flex min-h-11 items-center rounded-lg bg-primary px-4 text-sm font-medium text-primary-foreground hover:opacity-90"
        >
          {t("json")}
        </button>
        <button
          type="button"
          onClick={() => download("csv")}
          className="inline-flex min-h-11 items-center rounded-lg border border-border bg-card px-4 text-sm font-medium text-card-foreground hover:bg-accent"
        >
          {t("csv")}
        </button>
      </div>
    </Card>
  );
}
