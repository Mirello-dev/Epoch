"use client";

import { useState } from "react";
import { useTranslations } from "next-intl";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { createApiKey, fetchApiKeys, revokeApiKey } from "@/lib/keys";
import type { CreatedApiKey } from "@/lib/types";
import { useToast } from "@/components/ui/Toast";
import SettingsSection, { FieldLabel } from "./SettingsSection";
import Button from "@/components/ui/Button";
import Input from "@/components/ui/Input";
import { Dialog } from "@/components/ui/Dialog";

function formatDate(value: string | null, fallback: string): string {
  return value ? new Date(value).toLocaleDateString() : fallback;
}

export default function ApiKeysSection() {
  const t = useTranslations("settings.apiKeys");
  const queryClient = useQueryClient();
  const toast = useToast();

  const { data: keys = [] } = useQuery({ queryKey: ["apiKeys"], queryFn: fetchApiKeys });

  const [createOpen, setCreateOpen] = useState(false);
  const [name, setName] = useState("");
  const [expiry, setExpiry] = useState("");
  const [created, setCreated] = useState<CreatedApiKey | null>(null);
  const [copied, setCopied] = useState(false);

  const createMutation = useMutation({
    mutationFn: () => createApiKey(name, expiry ? new Date(expiry).toISOString() : null),
    onSuccess: (key) => {
      setCreated(key);
      setCreateOpen(false);
      setName("");
      setExpiry("");
      queryClient.invalidateQueries({ queryKey: ["apiKeys"] });
    },
  });

  const revokeMutation = useMutation({
    mutationFn: (id: string) => revokeApiKey(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["apiKeys"] }),
  });

  async function copyKey() {
    if (!created) return;
    await navigator.clipboard.writeText(created.key);
    setCopied(true);
    toast.success(t("copied"));
  }

  return (
    <SettingsSection title={t("title")}>
      <div>
        <Button text={t("new")} keyName="n" onClick={() => setCreateOpen(true)} />
      </div>

      {keys.length === 0 ? (
        <p className="italic text-secondary">{t("empty")}</p>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full border-collapse text-sm">
            <thead>
              <tr className="border-b border-border text-left text-secondary">
                <th className="py-2 pr-4 font-medium">{t("name")}</th>
                <th className="py-2 pr-4 font-medium">{t("created")}</th>
                <th className="py-2 pr-4 font-medium">{t("expires")}</th>
                <th className="py-2 pr-4 font-medium">{t("lastUsed")}</th>
                <th className="py-2" />
              </tr>
            </thead>
            <tbody>
              {keys.map((key) => (
                <tr key={key.id} className="border-b border-border">
                  <td className="py-3 pr-4 text-fg">{key.name}</td>
                  <td className="py-3 pr-4 font-mono text-muted">{formatDate(key.createdAt, "")}</td>
                  <td className="py-3 pr-4 font-mono text-muted">{formatDate(key.expiresAt, t("noExpiry"))}</td>
                  <td className="py-3 pr-4 font-mono text-muted">{formatDate(key.lastUsedAt, t("never"))}</td>
                  <td className="py-3 text-right">
                    <Button text={t("revoke")} red onClick={() => revokeMutation.mutate(key.id)} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <Dialog open={createOpen} onOpenChange={setCreateOpen} title={t("createTitle")}>
        <form
          onSubmit={(e) => {
            e.preventDefault();
            createMutation.mutate();
          }}
          className="flex flex-col gap-4"
        >
          <div>
            <FieldLabel htmlFor="key-name">{t("name")}</FieldLabel>
            <Input
              id="key-name"
              required
              placeholder={t("namePlaceholder")}
              value={name}
              onChange={(e) => setName(e.target.value)}
            />
          </div>
          <div>
            <FieldLabel htmlFor="key-expiry">{t("expiryLabel")}</FieldLabel>
            <Input
              id="key-expiry"
              type="date"
              value={expiry}
              onChange={(e) => setExpiry(e.target.value)}
            />
          </div>
          <Button type="submit" text={t("create")} keyName="enter" disabled={createMutation.isPending} />
        </form>
      </Dialog>

      <Dialog
        open={created !== null}
        onOpenChange={(open) => {
          if (!open) {
            setCreated(null);
            setCopied(false);
          }
        }}
        title={t("createdTitle")}
        description={t("createdWarning")}
      >
        <code
          data-testid="api-key-value"
          className="block break-all border border-border bg-element px-3 py-2 font-mono text-sm text-fg"
        >
          {created?.key}
        </code>
        <div className="flex flex-wrap justify-end gap-6">
          <Button text={copied ? t("copied") : t("copy")} keyName="c" onClick={copyKey} />
          <Button
            text={t("close")}
            onClick={() => {
              setCreated(null);
              setCopied(false);
            }}
          />
        </div>
      </Dialog>
    </SettingsSection>
  );
}
