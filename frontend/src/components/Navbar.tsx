"use client";

import Image from "next/image";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { logout } from "@/lib/auth";
import { useKeybind } from "@/hooks/useKeybind";
import ThemeToggle from "@/components/ThemeToggle";

export default function Navbar() {
  const t = useTranslations("nav");
  const pathname = usePathname();
  const router = useRouter();
  const queryClient = useQueryClient();

  const links = [
    { href: "/dashboard", label: t("dashboard") },
    { href: "/leaderboard", label: t("leaderboard") },
    { href: "/settings", label: t("settings") },
  ];

  async function handleLogout() {
    await logout();
    queryClient.clear();
    router.push("/login");
  }

  useKeybind("Alt+L", handleLogout);

  return (
    <nav className="flex items-center justify-between gap-4">
      <Link href="/dashboard" aria-label="Epoch" className="shrink-0">
        <Image src="/epoch-logo.svg" alt="Epoch" width={28} height={28} priority className="rounded-md" />
      </Link>
      <div className="flex items-center gap-4 sm:gap-6">
        {links.map((link) => {
          const active = pathname === link.href || pathname.startsWith(`${link.href}/`);
          return (
            <Link
              key={link.href}
              href={link.href}
              className={`text-sm transition-colors hover:text-fg ${active ? "text-fg" : "text-secondary"}`}
            >
              {link.label}
            </Link>
          );
        })}
        <ThemeToggle />
        <button
          type="button"
          onClick={handleLogout}
          className="text-sm text-secondary transition-colors hover:text-fg"
        >
          {t("logout")}
        </button>
      </div>
    </nav>
  );
}
