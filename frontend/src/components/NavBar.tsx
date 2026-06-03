"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { logout } from "@/lib/auth";
import Button from "@/components/ui/Button";
import ThemeToggle from "@/components/ThemeToggle";

export default function NavBar() {
  const t = useTranslations("nav");
  const pathname = usePathname();
  const router = useRouter();
  const queryClient = useQueryClient();

  const links = [
    { href: "/dashboard", label: t("dashboard") },
    { href: "/settings", label: t("settings") },
    { href: "/leaderboard", label: t("leaderboard") },
  ];

  async function handleLogout() {
    await logout();
    queryClient.clear();
    router.push("/login");
  }

  return (
    <header className="border-b border-border bg-card">
      <nav className="mx-auto flex max-w-6xl flex-wrap items-center gap-x-4 gap-y-2 px-4 py-3">
        <Link href="/dashboard" className="text-lg font-semibold text-foreground">
          Epoch
        </Link>
        <div className="flex flex-1 flex-wrap items-center gap-1">
          {links.map((link) => {
            const active = pathname === link.href || pathname.startsWith(`${link.href}/`);
            return (
              <Link
                key={link.href}
                href={link.href}
                className={`inline-flex min-h-11 items-center rounded-lg px-3 text-sm font-medium transition ${
                  active ? "bg-accent text-primary" : "text-muted hover:text-foreground"
                }`}
              >
                {link.label}
              </Link>
            );
          })}
        </div>
        <div className="flex items-center gap-2">
          <ThemeToggle />
          <Button variant="secondary" onClick={handleLogout}>
            {t("logout")}
          </Button>
        </div>
      </nav>
    </header>
  );
}
