import type { ReactNode } from "react";
import ThemeToggle from "@/components/ThemeToggle";

interface AuthCardProps {
  description: ReactNode;
  children: ReactNode;
}

// Centered auth screen: large wordmark + description, then the slotted form and
// buttons. No surrounding box, matching the flat aesthetic.
export default function AuthCard({ description, children }: AuthCardProps) {
  return (
    <div className="relative flex min-h-dvh flex-col items-center justify-center gap-6 px-4 py-10">
      <div className="absolute right-4 top-4 sm:right-6 sm:top-6">
        <ThemeToggle />
      </div>
      <div className="flex flex-col items-center gap-2 text-center">
        <h1 className="font-display text-4xl font-semibold tracking-tight text-fg">Epoch</h1>
        <p className="max-w-xs text-sm text-secondary">{description}</p>
      </div>
      <div className="flex w-full max-w-sm flex-col gap-6">{children}</div>
    </div>
  );
}
