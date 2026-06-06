"use client";

import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { useTranslations } from "next-intl";
import { fetchDashboardStats } from "@/lib/keys";
import { splitDuration } from "@/lib/format";
import type { DashboardRange } from "@/lib/types";
import { useKeybind } from "@/hooks/useKeybind";
import { useCurrentUser } from "@/hooks/useCurrentUser";
import { useTimezoneSync } from "@/hooks/useTimezoneSync";
import AppShell from "@/components/AppShell";
import LeaderboardSetup from "@/components/LeaderboardSetup";
import StatSection from "@/components/dashboard/StatSection";
import ActivityChart from "@/components/dashboard/ActivityChart";
import Select, { type SelectItem } from "@/components/ui/Select";

const RANGE_KEYS: Record<DashboardRange, string> = {
  today: "t",
  yesterday: "y",
  "7d": "w",
  "90d": "m",
  all: "a",
};

export default function DashboardPage() {
  const t = useTranslations("dashboard");
  const tCommon = useTranslations("common");
  const [range, setRange] = useState<DashboardRange>("today");

  useTimezoneSync();
  const { data: user } = useCurrentUser();

  const { data } = useQuery({
    queryKey: ["dashboard", range],
    queryFn: ({ signal }) => fetchDashboardStats(range, signal),
  });

  const daily = range === "7d" || range === "90d" || range === "all";
  const { hours, minutes } = splitDuration(data?.totalSeconds ?? 0);

  const rangeItems: SelectItem[] = (Object.keys(RANGE_KEYS) as DashboardRange[]).map((value) => ({
    value,
    label: t(`ranges.${value}`),
    keyName: RANGE_KEYS[value].toUpperCase(),
  }));

  useKeybind("t", () => setRange("today"));
  useKeybind("y", () => setRange("yesterday"));
  useKeybind("w", () => setRange("7d"));
  useKeybind("m", () => setRange("90d"));
  useKeybind("a", () => setRange("all"));

  const sections = [
    { title: t("byProject"), items: data?.byProject ?? [] },
    { title: t("byLanguage"), items: data?.byLanguage ?? [] },
    { title: t("byIde"), items: data?.byIde ?? [] },
    { title: t("byOs"), items: data?.byOs ?? [] },
  ];

  const bottomBar = (
    <div className="flex items-center justify-between pt-4">
      <span className="font-mono text-base text-secondary">
        {tCommon("hours", { hours, minutes })}
      </span>
      <Select items={rangeItems} value={range} onChange={(v) => setRange(v as DashboardRange)} />
    </div>
  );

  return (
    <AppShell bottomBar={bottomBar}>
      <div className="flex flex-col gap-6">
        <h1 className="sr-only">{t("title")}</h1>
        <LeaderboardSetup />

        <div className="border border-border p-4">
          {data && data.series.length > 0 ? (
            <ActivityChart series={data.series} daily={daily} timeZone={user?.timeZone} />
          ) : (
            <p className="py-16 text-center italic text-secondary">{t("noData")}</p>
          )}
        </div>

        <div className="grid grid-cols-1 gap-x-6 gap-y-6 md:grid-cols-2">
          {sections.map((section) => (
            <StatSection key={section.title} title={section.title} items={section.items} />
          ))}
        </div>
      </div>
    </AppShell>
  );
}
