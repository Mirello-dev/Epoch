"use client";

import { useEffect } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { updateProfile } from "@/lib/auth";
import { useCurrentUser } from "./useCurrentUser";

const ATTEMPTED_KEY = "epoch_tz_detected";

/**
 * Adopts the browser's timezone for a user who has never set one (still on the
 * "UTC" default), so stats line up with their local day without a manual step.
 * Runs at most once per browser; the settings selector remains the way to
 * override it afterwards.
 */
export function useTimezoneSync() {
  const { data: user } = useCurrentUser();
  const queryClient = useQueryClient();

  useEffect(() => {
    if (!user || user.timeZone !== "UTC") return;
    if (localStorage.getItem(ATTEMPTED_KEY)) return;

    const detected = Intl.DateTimeFormat().resolvedOptions().timeZone;
    localStorage.setItem(ATTEMPTED_KEY, "1");
    if (!detected || detected === "UTC") return;

    updateProfile({ timeZone: detected })
      .then(() => queryClient.invalidateQueries({ queryKey: ["currentUser"] }))
      .catch(() => {});
  }, [user, queryClient]);
}
