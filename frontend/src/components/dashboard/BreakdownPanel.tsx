"use client";

import { Card } from "@/components/ui/Card";
import { percentage } from "@/lib/format";
import DurationText from "./DurationText";
import type { BreakdownItem } from "@/lib/types";

export default function BreakdownPanel({
  title,
  items,
  emptyLabel,
}: {
  title: string;
  items: BreakdownItem[];
  emptyLabel: string;
}) {
  const total = items.reduce((sum, item) => sum + item.totalSeconds, 0);

  return (
    <Card>
      <h3 className="mb-4 text-sm font-semibold text-foreground">{title}</h3>
      {items.length === 0 ? (
        <p className="text-sm text-muted">{emptyLabel}</p>
      ) : (
        <ul className="space-y-3">
          {items.slice(0, 8).map((item) => (
            <li key={item.key}>
              <div className="mb-1 flex items-center justify-between gap-2 text-sm">
                <span className="truncate text-foreground">{item.key}</span>
                <span className="shrink-0 text-muted">
                  <DurationText seconds={item.totalSeconds} />
                </span>
              </div>
              <div className="h-2 overflow-hidden rounded-full bg-accent">
                <div
                  className="h-full rounded-full bg-primary"
                  style={{ width: `${percentage(item.totalSeconds, total)}%` }}
                />
              </div>
            </li>
          ))}
        </ul>
      )}
    </Card>
  );
}
