"use client";

import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { useTranslations } from "next-intl";
import { fetchDashboardStats } from "@/lib/keys";
import type { DashboardRange } from "@/lib/types";
import { Card } from "@/components/ui/Card";
import RangeSelector from "@/components/dashboard/RangeSelector";
import StatsCards from "@/components/dashboard/StatsCards";
import BreakdownPanel from "@/components/dashboard/BreakdownPanel";
import ActivityChart from "@/components/dashboard/ActivityChart";

export default function DashboardPage() {
  const t = useTranslations("dashboard");
  const [range, setRange] = useState<DashboardRange>("today");

  const { data, isLoading } = useQuery({
    queryKey: ["dashboard", range],
    queryFn: ({ signal }) => fetchDashboardStats(range, signal),
  });

  const daily = range === "7d" || range === "90d" || range === "all";

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <h1 className="text-2xl font-bold text-foreground">{t("title")}</h1>
        <RangeSelector value={range} onChange={setRange} />
      </div>

      {isLoading || !data ? (
        <Card>
          <p className="text-sm text-muted">{t("noData")}</p>
        </Card>
      ) : (
        <>
          <StatsCards stats={data} />

          <Card>
            <h2 className="mb-4 text-sm font-semibold text-foreground">{t("activity")}</h2>
            {data.series.length === 0 ? (
              <p className="text-sm text-muted">{t("noData")}</p>
            ) : (
              <ActivityChart series={data.series} daily={daily} />
            )}
          </Card>

          <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
            <BreakdownPanel title={t("byProject")} items={data.byProject} emptyLabel={t("noData")} />
            <BreakdownPanel title={t("byLanguage")} items={data.byLanguage} emptyLabel={t("noData")} />
            <BreakdownPanel title={t("byIde")} items={data.byIde} emptyLabel={t("noData")} />
            <BreakdownPanel title={t("byOs")} items={data.byOs} emptyLabel={t("noData")} />
          </div>
        </>
      )}
    </div>
  );
}
