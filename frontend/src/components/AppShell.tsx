import type { ReactNode } from "react";
import Navbar from "@/components/Navbar";

interface AppShellProps {
  children: ReactNode;
  bottomBar?: ReactNode;
}

/*
  Shared layout for every authenticated screen: padded full-height column with a
  Navbar on top, a scrollable content area with subtle fade edges, and an
  optional bottom bar (used by the dashboard for total time + range).
*/
export default function AppShell({ children, bottomBar }: AppShellProps) {
  return (
    <div className="flex min-h-dvh flex-col px-4 py-4 sm:px-6 sm:py-6">
      <Navbar />
      <div className="relative flex-1">
        <div
          aria-hidden
          className="pointer-events-none sticky top-0 z-[5] h-6 bg-gradient-to-b from-background to-transparent"
        />
        <main className="-mt-6 pb-6">{children}</main>
        <div
          aria-hidden
          className="pointer-events-none sticky bottom-0 z-[5] h-6 bg-gradient-to-t from-background to-transparent"
        />
      </div>
      {bottomBar}
    </div>
  );
}
