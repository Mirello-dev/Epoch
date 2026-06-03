"use client";

import { useMemo } from "react";
import {
  CartesianGrid,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { toMinutes } from "@/lib/format";
import type { HourlySeriesPoint } from "@/lib/types";

const PALETTE = [
  "#4f46e5",
  "#0891b2",
  "#16a34a",
  "#d97706",
  "#dc2626",
  "#7c3aed",
  "#db2777",
  "#0d9488",
];

interface ChartRow {
  bucket: string;
  label: string;
  [project: string]: number | string;
}

export default function ActivityChart({
  series,
  daily,
}: {
  series: HourlySeriesPoint[];
  daily: boolean;
}) {
  const { rows, projects } = useMemo(() => {
    const projectSet = new Set<string>();
    const byBucket = new Map<string, ChartRow>();

    for (const point of series) {
      projectSet.add(point.project);
      const date = new Date(point.bucket);
      const label = daily
        ? date.toLocaleDateString(undefined, { month: "short", day: "numeric" })
        : date.toLocaleTimeString(undefined, { hour: "2-digit", minute: "2-digit" });

      const existing = byBucket.get(point.bucket) ?? { bucket: point.bucket, label };
      existing[point.project] = (Number(existing[point.project] ?? 0)) + toMinutes(point.totalSeconds);
      byBucket.set(point.bucket, existing);
    }

    const sorted = [...byBucket.values()].sort((a, b) => a.bucket.localeCompare(b.bucket));
    return { rows: sorted, projects: [...projectSet] };
  }, [series, daily]);

  return (
    <div className="h-72 w-full">
      <ResponsiveContainer width="100%" height="100%">
        <LineChart data={rows} margin={{ top: 8, right: 8, bottom: 0, left: -16 }}>
          <CartesianGrid strokeDasharray="3 3" stroke="var(--border)" />
          <XAxis dataKey="label" stroke="var(--muted)" fontSize={12} />
          <YAxis stroke="var(--muted)" fontSize={12} />
          <Tooltip
            contentStyle={{
              background: "var(--card)",
              border: "1px solid var(--border)",
              borderRadius: 8,
              color: "var(--card-foreground)",
            }}
            formatter={(value, name) => [`${value}m`, String(name)]}
          />
          {projects.map((project, index) => (
            <Line
              key={project}
              type="monotone"
              dataKey={project}
              stroke={PALETTE[index % PALETTE.length]}
              strokeWidth={2}
              dot={false}
              connectNulls
            />
          ))}
        </LineChart>
      </ResponsiveContainer>
    </div>
  );
}
