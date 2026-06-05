"use client";

import { useEffect, useState } from "react";
import { useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { updateProfile } from "@/lib/auth";
import { useKeybind } from "@/hooks/useKeybind";
import { useToast } from "@/components/ui/Toast";
import Button from "@/components/ui/Button";

const DISMISS_KEY = "epoch_leaderboard_setup_seen";

// One-time opt-in banner (the only place besides the chart where the accent
// colour appears as a fill). Decision is remembered locally so it shows once.
export default function LeaderboardSetup() {
  const t = useTranslations("leaderboardSetup");
  const toast = useToast();
  const queryClient = useQueryClient();

  // Start hidden on both server and first client render to avoid a hydration
  // mismatch, then reveal after mount only if the user has not decided yet.
  const [visible, setVisible] = useState(false);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect -- client-only localStorage read
    setVisible(window.localStorage.getItem(DISMISS_KEY) !== "1");
  }, []);

  async function decide(participate: boolean) {
    window.localStorage.setItem(DISMISS_KEY, "1");
    setVisible(false);
    try {
      await updateProfile({ showOnLeaderboard: participate });
      await queryClient.invalidateQueries({ queryKey: ["currentUser"] });
      toast.success(t("saved"));
    } catch {
      toast.error(t("failed"));
    }
  }

  useKeybind("Alt+Y", () => decide(true), { enabled: visible });
  useKeybind("Alt+N", () => decide(false), { enabled: visible });

  if (!visible) return null;

  return (
    <div className="flex flex-col justify-between gap-4 border border-accent bg-[color-mix(in_srgb,var(--accent)_24%,transparent)] p-4 sm:flex-row sm:items-center">
      <div>
        <h2 className="text-lg font-medium text-fg">{t("title")}</h2>
        <p className="mt-1 text-xs text-secondary">{t("description")}</p>
      </div>
      <div className="flex gap-6">
        <Button text={t("yes")} keyName="Alt+Y" onClick={() => decide(true)} />
        <Button text={t("no")} keyName="Alt+N" onClick={() => decide(false)} />
      </div>
    </div>
  );
}
