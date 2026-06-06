"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { deleteAccount } from "@/lib/auth";
import { useErrorText } from "@/hooks/useErrorText";
import { useToast } from "@/components/ui/Toast";
import SettingsSection from "./SettingsSection";
import Button from "@/components/ui/Button";
import Input from "@/components/ui/Input";
import { Dialog } from "@/components/ui/Dialog";

export default function DangerZoneSection() {
  const t = useTranslations("settings.account");
  const tAuth = useTranslations("auth");
  const tCommon = useTranslations("common");
  const router = useRouter();
  const queryClient = useQueryClient();
  const errorText = useErrorText();
  const toast = useToast();

  const [open, setOpen] = useState(false);
  const [password, setPassword] = useState("");

  async function handleDelete(event: React.FormEvent) {
    event.preventDefault();
    try {
      await deleteAccount(password);
      queryClient.clear();
      router.push("/login");
    } catch (err) {
      toast.error(errorText(err));
    }
  }

  return (
    <SettingsSection title={t("dangerZone")}>
      <p className="text-sm text-secondary">{t("deleteWarning")}</p>
      <div>
        <Button text={t("deleteAccount")} keyName="Alt+D" red onClick={() => setOpen(true)} />
      </div>

      <Dialog
        open={open}
        onOpenChange={setOpen}
        title={t("deleteConfirmTitle")}
        description={t("deleteConfirmBody")}
      >
        <form onSubmit={handleDelete} className="flex flex-col gap-4">
          <Input
            type="password"
            autoComplete="current-password"
            aria-label={tAuth("passwordLabel")}
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
          <div className="flex flex-wrap justify-end gap-6">
            <Button text={tCommon("cancel")} onClick={() => setOpen(false)} />
            <Button type="submit" text={t("deleteConfirmButton")} red />
          </div>
        </form>
      </Dialog>
    </SettingsSection>
  );
}
