"use client";

import * as DialogPrimitive from "@radix-ui/react-dialog";
import { X } from "lucide-react";
import StatBar from "./StatBar";
import DurationText from "@/components/dashboard/DurationText";
import { percentage as pct } from "@/lib/format";
import type { BreakdownItem } from "@/lib/types";

interface ListModalProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  title: string;
  items: BreakdownItem[];
}

// Square full-list modal opened from a section's "DETAILS" link. Items are
// shown as animated stat-bars sorted by time (descending).
export function ListModal({ open, onOpenChange, title, items }: ListModalProps) {
  const total = items.reduce((sum, item) => sum + item.totalSeconds, 0);
  const max = items.reduce((m, item) => Math.max(m, item.totalSeconds), 0);
  const sorted = [...items].sort((a, b) => b.totalSeconds - a.totalSeconds);

  return (
    <DialogPrimitive.Root open={open} onOpenChange={onOpenChange}>
      <DialogPrimitive.Portal>
        <DialogPrimitive.Overlay className="fixed inset-0 z-40 bg-black/50" />
        <DialogPrimitive.Content
          aria-describedby={undefined}
          className="fixed left-1/2 top-1/2 z-50 flex max-h-[80vh] w-[90%] max-w-[600px] -translate-x-1/2 -translate-y-1/2 flex-col border border-border bg-background shadow-[0_4px_16px_rgba(0,0,0,0.25)] focus:outline-none"
        >
          <div className="flex items-center justify-between border-b border-border p-4">
            <DialogPrimitive.Title className="heading-eyebrow">{title}</DialogPrimitive.Title>
            <DialogPrimitive.Close
              aria-label="Close"
              className="flex size-8 items-center justify-center text-secondary transition-colors hover:text-fg"
            >
              <X size={18} />
            </DialogPrimitive.Close>
          </div>
          <div className="flex flex-col gap-0 overflow-y-auto p-2">
            {sorted.map((item) => (
              <StatBar
                key={item.key}
                name={item.key}
                percentage={pct(item.totalSeconds, total)}
                barWidth={pct(item.totalSeconds, max)}
                time={<DurationText seconds={item.totalSeconds} />}
                animate
              />
            ))}
          </div>
        </DialogPrimitive.Content>
      </DialogPrimitive.Portal>
    </DialogPrimitive.Root>
  );
}
