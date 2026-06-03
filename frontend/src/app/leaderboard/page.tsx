"use client";

import Link from "next/link";
import { useQuery } from "@tanstack/react-query";
import { useTranslations } from "next-intl";
import { fetchLeaderboard } from "@/lib/keys";
import { Card } from "@/components/ui/Card";
import DurationText from "@/components/dashboard/DurationText";
import ThemeToggle from "@/components/ThemeToggle";

export default function LeaderboardPage() {
  const t = useTranslations("leaderboard");
  const tNav = useTranslations("nav");

  const { data } = useQuery({
    queryKey: ["leaderboard"],
    queryFn: fetchLeaderboard,
  });

  const entries = data?.entries ?? [];

  return (
    <div className="min-h-screen">
      <header className="border-b border-border bg-card">
        <nav className="mx-auto flex max-w-4xl items-center justify-between px-4 py-3">
          <Link href="/" className="text-lg font-semibold text-foreground">
            Epoch
          </Link>
          <div className="flex items-center gap-2">
            <ThemeToggle />
            <Link
              href="/login"
              className="inline-flex min-h-11 items-center rounded-lg px-3 text-sm font-medium text-primary"
            >
              {tNav("login")}
            </Link>
          </div>
        </nav>
      </header>

      <main className="mx-auto max-w-4xl px-4 py-8">
        <h1 className="text-2xl font-bold text-foreground">{t("title")}</h1>
        <p className="mt-1 text-sm text-muted">{t("subtitle")}</p>

        <Card className="mt-6 p-0">
          {entries.length === 0 ? (
            <p className="p-5 text-sm text-muted">{t("empty")}</p>
          ) : (
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border text-left text-muted">
                  <th className="px-4 py-3 font-medium">{t("rank")}</th>
                  <th className="px-4 py-3 font-medium">{t("user")}</th>
                  <th className="px-4 py-3 text-right font-medium">{t("totalTime")}</th>
                </tr>
              </thead>
              <tbody>
                {entries.map((entry, index) => (
                  <tr
                    key={entry.anonymousRank + index}
                    className={`border-b border-border last:border-0 ${
                      entry.isCurrentUser ? "bg-accent font-medium" : ""
                    }`}
                  >
                    <td className="px-4 py-3 text-muted">#{index + 1}</td>
                    <td className="px-4 py-3 text-foreground">
                      {entry.anonymousRank}
                      {entry.isCurrentUser && (
                        <span className="ml-2 rounded bg-primary px-1.5 py-0.5 text-xs text-primary-foreground">
                          {t("you")}
                        </span>
                      )}
                    </td>
                    <td className="px-4 py-3 text-right text-foreground">
                      <DurationText seconds={entry.totalSeconds} />
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </Card>
      </main>
    </div>
  );
}
