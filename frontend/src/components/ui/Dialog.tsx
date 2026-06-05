"use client";

import * as DialogPrimitive from "@radix-ui/react-dialog";
import type { ReactNode } from "react";

interface DialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  title: string;
  description?: string;
  children: ReactNode;
}

/*
  Square, bordered modal dialog (no border-radius) with a dimmed backdrop.
  Title (18px / 500) and optional description sit above the slotted content.
*/
export function Dialog({ open, onOpenChange, title, description, children }: DialogProps) {
  return (
    <DialogPrimitive.Root open={open} onOpenChange={onOpenChange}>
      <DialogPrimitive.Portal>
        <DialogPrimitive.Overlay className="fixed inset-0 z-40 bg-black/50" />
        <DialogPrimitive.Content
          aria-describedby={undefined}
          className="fixed left-1/2 top-1/2 z-50 flex w-[90%] max-w-[500px] -translate-x-1/2 -translate-y-1/2 flex-col gap-4 border border-border bg-background p-6 shadow-[0_4px_16px_rgba(0,0,0,0.25)] focus:outline-none"
        >
          <div className="flex flex-col gap-1">
            <DialogPrimitive.Title className="text-lg font-medium text-fg">{title}</DialogPrimitive.Title>
            {description && <p className="text-sm text-secondary">{description}</p>}
          </div>
          {children}
        </DialogPrimitive.Content>
      </DialogPrimitive.Portal>
    </DialogPrimitive.Root>
  );
}
