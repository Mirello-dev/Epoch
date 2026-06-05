"use client";

import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { useTranslations } from "next-intl";
import { fetchLeaderboard } from "@/lib/keys";
import { splitDuration } from "@/lib/format";
import AppShell from "@/components/AppShell";
import type { LeaderboardItem } from "@/lib/types";

type SortKey = "rank" | "time";
type SortDir = "asc" | "desc";

function timeLabel(seconds: number): string {
  const { hours, minutes } = splitDuration(seconds);
  return `${hours}h ${minutes}m`;
}

export default function LeaderboardPage() {
  const t = useTranslations("leaderboard");
  const [sortKey, setSortKey] = useState<SortKey>("time");
  const [sortDir, setSortDir] = useState<SortDir>("desc");

  const { data } = useQuery({ queryKey: ["leaderboard"], queryFn: fetchLeaderboard });
  const entries = data?.entries ?? [];

  function toggleSort(key: SortKey) {
    if (key === sortKey) {
      setSortDir((d) => (d === "asc" ? "desc" : "asc"));
    } else {
      setSortKey(key);
      setSortDir("desc");
    }
  }

  const sorted = [...entries].sort((a, b) => {
    const factor = sortDir === "asc" ? 1 : -1;
    if (sortKey === "time") return (a.totalSeconds - b.totalSeconds) * factor;
    return a.anonymousRank.localeCompare(b.anonymousRank) * factor;
  });

  const indicator = (key: SortKey) =>
    sortKey === key ? (sortDir === "asc" ? " ↑" : " ↓") : "";

  return (
    <AppShell>
      <div className="flex flex-col gap-6 pt-2">
        <div>
          <h1 className="text-lg font-medium text-fg">{t("title")}</h1>
          <p className="mt-1 text-sm text-secondary">{t("subtitle")}</p>
        </div>

        {sorted.length === 0 ? (
          <p className="italic text-secondary">{t("empty")}</p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full border-collapse">
              <thead>
                <tr className="select-none border border-border bg-background">
                  <th
                    onClick={() => toggleSort("rank")}
                    className={`cursor-pointer px-4 py-3 text-left text-sm font-medium ${
                      sortKey === "rank" ? "text-fg" : "text-secondary"
                    }`}
                  >
                    {t("user")}
                    {indicator("rank")}
                  </th>
                  <th
                    onClick={() => toggleSort("time")}
                    className={`cursor-pointer px-4 py-3 text-right text-sm font-medium ${
                      sortKey === "time" ? "text-fg" : "text-secondary"
                    }`}
                  >
                    {t("totalTime")}
                    {indicator("time")}
                  </th>
                </tr>
              </thead>
              <tbody>
                {sorted.map((entry: LeaderboardItem, index) => (
                  <tr
                    key={entry.anonymousRank + index}
                    className={`h-12 border-b border-border ${entry.isCurrentUser ? "bg-element" : ""}`}
                  >
                    <td className="px-4 font-mono text-sm text-muted">
                      {entry.anonymousRank}
                      {entry.isCurrentUser && (
                        <span className="ml-2 bg-accent px-1.5 py-0.5 font-sans text-xs text-background">
                          {t("you")}
                        </span>
                      )}
                    </td>
                    <td className="px-4 text-right font-mono text-sm text-secondary">
                      {timeLabel(entry.totalSeconds)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </AppShell>
  );
}
