"use client";

import { useCallback } from "react";
import { useTheme } from "next-themes";
import { useQueryClient } from "@tanstack/react-query";
import { updateProfile } from "@/lib/auth";
import { useCurrentUser } from "@/hooks/useCurrentUser";

/*
  Single source of truth for theme changes. Applies the theme through
  next-themes (so the navbar toggle and the Preferences selector stay in sync,
  both reading next-themes' live value) and persists it to the user profile when
  authenticated. On the unauthenticated auth screens persistence is skipped.
*/
export function useThemeSync() {
  const { theme, resolvedTheme, setTheme } = useTheme();
  const queryClient = useQueryClient();
  const { data: user } = useCurrentUser();

  const applyTheme = useCallback(
    async (value: string) => {
      setTheme(value);
      if (!user) {
        return;
      }
      try {
        await updateProfile({ preferredTheme: value });
        await queryClient.invalidateQueries({ queryKey: ["currentUser"] });
      } catch {
        // The local theme still applies even if persistence fails.
      }
    },
    [setTheme, user, queryClient],
  );

  return { theme, resolvedTheme, applyTheme };
}
