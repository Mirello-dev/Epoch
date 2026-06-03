"use client";

import { useTranslations } from "next-intl";
import { splitDuration } from "@/lib/format";

export default function DurationText({ seconds }: { seconds: number }) {
  const t = useTranslations("common");
  const { hours, minutes } = splitDuration(seconds);
  return <>{t("hours", { hours, minutes })}</>;
}
