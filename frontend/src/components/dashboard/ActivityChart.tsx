"use client";

import { useMemo } from "react";
import {
  Area,
  AreaChart,
  CartesianGrid,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { toMinutes } from "@/lib/format";
import type { HourlySeriesPoint } from "@/lib/types";

function formatMinutes(minutes: number): string {
  const h = Math.floor(minutes / 60);
  const m = minutes % 60;
  return h > 0 ? `${h}h ${m}m` : `${m}m`;
}

// Single accent line with a filled area showing total activity per time bucket,
// matching the flat chart aesthetic: square tooltip, monospace muted ticks.
export default function ActivityChart({
  series,
  daily,
  timeZone,
}: {
  series: HourlySeriesPoint[];
  daily: boolean;
  timeZone?: string;
}) {
  const rows = useMemo(() => {
    const byBucket = new Map<string, number>();
    for (const point of series) {
      byBucket.set(point.bucket, (byBucket.get(point.bucket) ?? 0) + point.totalSeconds);
    }
    return [...byBucket.entries()]
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([bucket, seconds]) => {
        const date = new Date(bucket);
        // Hourly buckets are instants shown in the user's timezone; daily buckets
        // already carry the local calendar date, so render them in UTC to avoid
        // shifting the date across a day boundary.
        const label = daily
          ? date.toLocaleDateString(undefined, { month: "short", day: "numeric", timeZone: "UTC" })
          : date.toLocaleTimeString(undefined, { hour: "2-digit", minute: "2-digit", timeZone });
        return { label, minutes: toMinutes(seconds) };
      });
  }, [series, daily, timeZone]);

  return (
    <div className="h-[300px] w-full sm:h-[350px]">
      <ResponsiveContainer width="100%" height="100%">
        <AreaChart data={rows} margin={{ top: 8, right: 8, bottom: 0, left: -8 }}>
          <CartesianGrid vertical={false} stroke="rgba(255,255,255,0.05)" />
          <XAxis
            dataKey="label"
            stroke="var(--text-muted)"
            tickLine={false}
            axisLine={false}
            fontFamily="var(--font-geist-mono)"
            fontSize={12}
          />
          <YAxis
            stroke="var(--text-muted)"
            tickLine={false}
            axisLine={false}
            width={48}
            fontFamily="var(--font-geist-mono)"
            fontSize={12}
            tickFormatter={(value: number) => formatMinutes(value)}
          />
          <Tooltip
            cursor={{ stroke: "var(--border)" }}
            contentStyle={{
              background: "var(--element)",
              border: "1px solid var(--border)",
              borderRadius: 0,
              color: "var(--text)",
              fontFamily: "var(--font-geist-mono)",
            }}
            labelStyle={{ color: "var(--text-secondary)" }}
            formatter={(value) => [formatMinutes(Number(value)), ""]}
          />
          <Area
            type="linear"
            dataKey="minutes"
            stroke="var(--accent)"
            strokeWidth={3}
            fill="var(--accent)"
            fillOpacity={0.12}
            dot={false}
            activeDot={{ r: 4 }}
          />
        </AreaChart>
      </ResponsiveContainer>
    </div>
  );
}
