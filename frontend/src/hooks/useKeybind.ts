"use client";

import { useEffect } from "react";

interface KeybindOptions {
  // Allow the binding to fire even while a form field is focused.
  allowInInput?: boolean;
  enabled?: boolean;
}

/*
  Registers a single keyboard shortcut. The spec is "Alt+L", "g", "enter", etc.
  Bindings are ignored while typing in a field unless allowInInput is set, so the
  keyboard-first hints never interfere with form entry.
*/
export function useKeybind(combo: string, handler: () => void, options: KeybindOptions = {}) {
  const { allowInInput = false, enabled = true } = options;

  useEffect(() => {
    if (!enabled) return;

    const parts = combo.toLowerCase().split("+");
    const needsAlt = parts.includes("alt");
    const targetKey = parts[parts.length - 1];

    function onKeyDown(event: KeyboardEvent) {
      const target = event.target as HTMLElement | null;
      const typing =
        target instanceof HTMLInputElement ||
        target instanceof HTMLTextAreaElement ||
        target instanceof HTMLSelectElement ||
        target?.isContentEditable;

      if (typing && !allowInInput) return;
      if (needsAlt !== event.altKey) return;

      const pressed = event.key.toLowerCase() === targetKey || (targetKey === "enter" && event.key === "Enter");
      if (!pressed) return;

      event.preventDefault();
      handler();
    }

    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [combo, handler, allowInInput, enabled]);
}
