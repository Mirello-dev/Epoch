"use client";

import { useState } from "react";
import { useTranslations } from "next-intl";
import { Maximize } from "lucide-react";
import StatBar from "@/components/ui/StatBar";
import { ListModal } from "@/components/ui/ListModal";
import DurationText from "./DurationText";
import { percentage } from "@/lib/format";
import type { BreakdownItem } from "@/lib/types";

const VISIBLE_LIMIT = 8;

export default function StatSection({ title, items }: { title: string; items: BreakdownItem[] }) {
  const t = useTranslations("dashboard");
  const [open, setOpen] = useState(false);

  const total = items.reduce((sum, item) => sum + item.totalSeconds, 0);
  const max = items.reduce((m, item) => Math.max(m, item.totalSeconds), 0);
  const visible = items.slice(0, VISIBLE_LIMIT);

  return (
    <section className="flex flex-col gap-2">
      <div className="flex items-center justify-between">
        <h2 className="heading-eyebrow">{title}</h2>
        {items.length > 0 && (
          <button
            type="button"
            onClick={() => setOpen(true)}
            className="flex items-center gap-1.5 text-sm text-fg transition-colors hover:text-accent"
          >
            <Maximize size={14} />
            {t("details")}
          </button>
        )}
      </div>

      {visible.length === 0 ? (
        <p className="italic text-secondary">{t("noData")}</p>
      ) : (
        <div className="flex flex-col">
          {visible.map((item) => (
            <StatBar
              key={item.key}
              name={item.key}
              percentage={percentage(item.totalSeconds, total)}
              barWidth={percentage(item.totalSeconds, max)}
              time={<DurationText seconds={item.totalSeconds} />}
            />
          ))}
        </div>
      )}

      <ListModal open={open} onOpenChange={setOpen} title={title} items={items} />
    </section>
  );
}
