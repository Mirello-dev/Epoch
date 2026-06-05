"use client";

import Link from "next/link";
import { useTranslations } from "next-intl";

export default function Footer() {
  const t = useTranslations("footer");

  return (
    <footer className="mt-10 flex flex-wrap items-center justify-center gap-x-6 gap-y-2 border-t border-border pt-4 text-xs text-muted">
      <span>{t("rights")}</span>
      <Link href="/privacy" className="transition-colors hover:text-fg">
        {t("privacy")}
      </Link>
      <Link href="/terms" className="transition-colors hover:text-fg">
        {t("terms")}
      </Link>
    </footer>
  );
}
