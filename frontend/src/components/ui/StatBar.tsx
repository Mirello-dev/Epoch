import type { ReactNode } from "react";

interface StatBarProps {
  name: string;
  percentage: number;
  barWidth: number;
  time: ReactNode;
  animate?: boolean;
}

/*
  The visual signature of the design: a row with Name | Percentage | Time and a
  background bar whose width is the entry's share relative to the largest entry.
  Square, no radius; text sits above the bar.
*/
export default function StatBar({ name, percentage, barWidth, time, animate = false }: StatBarProps) {
  return (
    <div className="relative grid h-[34px] grid-cols-[1fr_auto_auto] items-center gap-4 overflow-hidden px-2.5">
      <div
        aria-hidden
        className={`absolute inset-y-0 left-0 z-0 bg-element ${animate ? "transition-[width] duration-300 ease-in-out" : ""}`}
        style={{ width: `${Math.max(barWidth, 1.5)}%` }}
      />
      <span className="z-[1] truncate font-medium text-fg">{name}</span>
      <span className="z-[1] text-right font-semibold text-secondary tabular-nums">
        {percentage.toFixed(1)}%
      </span>
      <span className="z-[1] min-w-16 text-right font-medium text-fg font-mono">{time}</span>
    </div>
  );
}
