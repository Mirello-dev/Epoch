import type { ReactNode } from "react";
import Navbar from "@/components/Navbar";
import Footer from "@/components/Footer";

interface AppShellProps {
  children: ReactNode;
  bottomBar?: ReactNode;
}

/*
  Shared layout for every authenticated screen: padded full-height column with a
  Navbar on top, the content area, and an optional bottom bar (used by the
  dashboard for total time + range). The space below the navbar matches the
  page's top padding so the header sits symmetrically.
*/
export default function AppShell({ children, bottomBar }: AppShellProps) {
  return (
    <div className="flex min-h-dvh flex-col px-4 py-4 sm:px-6 sm:py-6">
      <Navbar />
      <main className="flex-1 pt-4 sm:pt-6">{children}</main>
      {bottomBar}
      <Footer />
    </div>
  );
}
