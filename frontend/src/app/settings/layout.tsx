import type { ReactNode } from "react";
import NavBar from "@/components/NavBar";

export default function SettingsLayout({ children }: { children: ReactNode }) {
  return (
    <div className="min-h-screen">
      <NavBar />
      <main className="mx-auto max-w-4xl px-4 py-6">{children}</main>
    </div>
  );
}
