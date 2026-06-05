"use client";

import Image from "next/image";
import Link from "next/link";
import { useLocale, useTranslations } from "next-intl";
import ThemeToggle from "@/components/ThemeToggle";
import Footer from "@/components/Footer";
import { getPrivacy, getTerms } from "@/lib/legal";

export default function LegalView({ kind }: { kind: "privacy" | "terms" }) {
  const locale = useLocale();
  const t = useTranslations("legal");
  const doc = kind === "privacy" ? getPrivacy(locale) : getTerms(locale);

  return (
    <div className="flex min-h-dvh flex-col px-4 py-4 sm:px-6 sm:py-6">
      <header className="flex items-center justify-between gap-4">
        <Link href="/" aria-label="Epoch" className="shrink-0">
          <Image src="/epoch-logo.svg" alt="Epoch" width={28} height={28} priority className="rounded-md" />
        </Link>
        <ThemeToggle />
      </header>

      <main className="mx-auto w-full max-w-2xl flex-1 pt-8">
        <h1 className="text-2xl font-bold text-fg">{doc.title}</h1>
        <p className="mt-1 font-mono text-xs text-muted">
          {t("updated")}: {doc.updated}
        </p>
        <p className="mt-6 text-sm text-secondary">{doc.intro}</p>

        <div className="mt-8 flex flex-col gap-6">
          {doc.sections.map((section) => (
            <section key={section.heading}>
              <h2 className="heading-eyebrow">{section.heading}</h2>
              <div className="mt-2 flex flex-col gap-2">
                {section.body.map((paragraph, index) => (
                  <p key={index} className="text-sm leading-relaxed text-secondary">
                    {paragraph}
                  </p>
                ))}
              </div>
            </section>
          ))}
        </div>

        <p className="mt-8 text-xs italic text-muted">{doc.disclaimer}</p>
      </main>

      <Footer />
    </div>
  );
}
