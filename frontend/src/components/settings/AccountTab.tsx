"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useTranslations } from "next-intl";
import { useQueryClient } from "@tanstack/react-query";
import { changePassword, deleteAccount } from "@/lib/auth";
import { useErrorText } from "@/hooks/useErrorText";
import { Card, FieldLabel } from "@/components/ui/Card";
import Button from "@/components/ui/Button";
import Input from "@/components/ui/Input";
import { Dialog } from "@/components/ui/Dialog";

export default function AccountTab() {
  const t = useTranslations("settings.account");
  const tAuth = useTranslations("auth");
  const tCommon = useTranslations("common");
  const router = useRouter();
  const queryClient = useQueryClient();
  const errorText = useErrorText();

  const [current, setCurrent] = useState("");
  const [next, setNext] = useState("");
  const [confirm, setConfirm] = useState("");
  const [passwordMessage, setPasswordMessage] = useState<string | null>(null);
  const [passwordError, setPasswordError] = useState<string | null>(null);

  const [dialogOpen, setDialogOpen] = useState(false);
  const [deletePassword, setDeletePassword] = useState("");
  const [deleteError, setDeleteError] = useState<string | null>(null);

  async function handleChangePassword(event: React.FormEvent) {
    event.preventDefault();
    setPasswordError(null);
    setPasswordMessage(null);
    if (next !== confirm) {
      setPasswordError(tAuth("passwordsDoNotMatch"));
      return;
    }
    try {
      await changePassword(current, next);
      setPasswordMessage(t("passwordChanged"));
      setCurrent("");
      setNext("");
      setConfirm("");
    } catch (err) {
      setPasswordError(errorText(err));
    }
  }

  async function handleDelete(event: React.FormEvent) {
    event.preventDefault();
    setDeleteError(null);
    try {
      await deleteAccount(deletePassword);
      queryClient.clear();
      router.push("/login");
    } catch (err) {
      setDeleteError(errorText(err));
    }
  }

  return (
    <div className="space-y-6">
      <Card>
        <h2 className="mb-4 text-base font-semibold text-foreground">{t("changePassword")}</h2>
        <form onSubmit={handleChangePassword} className="space-y-4" noValidate>
          <div>
            <FieldLabel htmlFor="current-password">{tAuth("currentPasswordLabel")}</FieldLabel>
            <Input
              id="current-password"
              type="password"
              autoComplete="current-password"
              required
              value={current}
              onChange={(e) => setCurrent(e.target.value)}
            />
          </div>
          <div>
            <FieldLabel htmlFor="new-password">{tAuth("newPasswordLabel")}</FieldLabel>
            <Input
              id="new-password"
              type="password"
              autoComplete="new-password"
              required
              minLength={8}
              value={next}
              onChange={(e) => setNext(e.target.value)}
            />
          </div>
          <div>
            <FieldLabel htmlFor="confirm-password">{tAuth("confirmPasswordLabel")}</FieldLabel>
            <Input
              id="confirm-password"
              type="password"
              autoComplete="new-password"
              required
              value={confirm}
              onChange={(e) => setConfirm(e.target.value)}
            />
          </div>
          {passwordError && <p role="alert" className="text-sm text-danger">{passwordError}</p>}
          {passwordMessage && <p className="text-sm text-primary">{passwordMessage}</p>}
          <Button type="submit">{t("changePasswordSubmit")}</Button>
        </form>
      </Card>

      <Card>
        <h2 className="mb-2 text-base font-semibold text-danger">{t("deleteAccount")}</h2>
        <p className="mb-4 text-sm text-muted">{t("deleteWarning")}</p>
        <Button variant="danger" onClick={() => setDialogOpen(true)}>
          {t("deleteAccount")}
        </Button>
      </Card>

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen} title={t("deleteConfirmTitle")}>
        <form onSubmit={handleDelete} className="space-y-4" noValidate>
          <p className="text-sm text-muted">{t("deleteConfirmBody")}</p>
          <Input
            type="password"
            autoComplete="current-password"
            aria-label={tAuth("passwordLabel")}
            required
            value={deletePassword}
            onChange={(e) => setDeletePassword(e.target.value)}
          />
          {deleteError && <p role="alert" className="text-sm text-danger">{deleteError}</p>}
          <div className="flex justify-end gap-2">
            <Button type="button" variant="secondary" onClick={() => setDialogOpen(false)}>
              {tCommon("cancel")}
            </Button>
            <Button type="submit" variant="danger">
              {t("deleteConfirmButton")}
            </Button>
          </div>
        </form>
      </Dialog>
    </div>
  );
}
