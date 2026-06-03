"use client";

import { useTranslations } from "next-intl";
import type { DashboardRange } from "@/lib/types";

const RANGES: DashboardRange[] = ["today", "yesterday", "7d", "90d", "all"];

export default function RangeSelector({
  value,
  onChange,
}: {
  value: DashboardRange;
  onChange: (range: DashboardRange) => void;
}) {
  const t = useTranslations("dashboard.ranges");

  return (
    <div className="flex flex-wrap gap-2" role="tablist" aria-label="time range">
      {RANGES.map((range) => (
        <button
          key={range}
          type="button"
          role="tab"
          aria-selected={value === range}
          onClick={() => onChange(range)}
          className={`min-h-11 rounded-lg border px-3 text-sm font-medium transition ${
            value === range
              ? "border-primary bg-primary text-primary-foreground"
              : "border-border bg-card text-muted hover:text-foreground"
          }`}
        >
          {t(range)}
        </button>
      ))}
    </div>
  );
}
