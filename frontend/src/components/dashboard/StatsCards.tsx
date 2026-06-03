"use client";

import { useTranslations } from "next-intl";
import { Card } from "@/components/ui/Card";
import DurationText from "./DurationText";
import type { DashboardStats } from "@/lib/types";

export default function StatsCards({ stats }: { stats: DashboardStats }) {
  const t = useTranslations("dashboard");

  const cards = [
    { label: t("totalTime"), value: <DurationText seconds={stats.totalSeconds} /> },
    { label: t("topProject"), value: stats.topProject ?? t("none") },
    { label: t("topLanguage"), value: stats.topLanguage ?? t("none") },
    { label: t("topIde"), value: stats.topIde ?? t("none") },
  ];

  return (
    <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
      {cards.map((card) => (
        <Card key={card.label}>
          <p className="text-sm text-muted">{card.label}</p>
          <p className="mt-2 text-2xl font-semibold text-foreground">{card.value}</p>
        </Card>
      ))}
    </div>
  );
}
