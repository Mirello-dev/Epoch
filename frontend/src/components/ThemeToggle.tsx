"use client";

import { Moon, Sun } from "lucide-react";
import { useEffect, useState } from "react";
import { useThemeSync } from "@/hooks/useThemeSync";

export default function ThemeToggle() {
  const { resolvedTheme, applyTheme } = useThemeSync();
  const [mounted, setMounted] = useState(false);

  // Theme is unknown during SSR; defer icon rendering until after hydration to
  // avoid a server/client mismatch.
  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect -- one-time mount flag
    setMounted(true);
  }, []);

  const isDark = resolvedTheme === "dark";

  return (
    <button
      type="button"
      aria-label="Toggle theme"
      onClick={() => applyTheme(isDark ? "light" : "dark")}
      className="flex size-9 items-center justify-center border border-border text-secondary transition-colors hover:text-fg"
    >
      {mounted ? isDark ? <Sun size={16} /> : <Moon size={16} /> : <span className="size-4" />}
    </button>
  );
}
