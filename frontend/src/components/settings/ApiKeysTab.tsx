"use client";

import { useState } from "react";
import { useTranslations } from "next-intl";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { createApiKey, fetchApiKeys, revokeApiKey } from "@/lib/keys";
import type { CreatedApiKey } from "@/lib/types";
import { Card } from "@/components/ui/Card";
import Button from "@/components/ui/Button";
import Input from "@/components/ui/Input";
import { FieldLabel } from "@/components/ui/Card";
import { Dialog } from "@/components/ui/Dialog";

function formatDate(value: string | null, fallback: string): string {
  if (!value) return fallback;
  return new Date(value).toLocaleDateString();
}

export default function ApiKeysTab() {
  const t = useTranslations("settings.apiKeys");
  const queryClient = useQueryClient();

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
  }

  return (
    <Card>
      <div className="mb-4 flex items-center justify-between">
        <h2 className="text-base font-semibold text-foreground">{t("title")}</h2>
        <Button onClick={() => setCreateOpen(true)}>{t("new")}</Button>
      </div>

      {keys.length === 0 ? (
        <p className="text-sm text-muted">{t("empty")}</p>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-border text-left text-muted">
                <th className="py-2 pr-4 font-medium">{t("name")}</th>
                <th className="py-2 pr-4 font-medium">{t("created")}</th>
                <th className="py-2 pr-4 font-medium">{t("expires")}</th>
                <th className="py-2 pr-4 font-medium">{t("lastUsed")}</th>
                <th className="py-2 font-medium" />
              </tr>
            </thead>
            <tbody>
              {keys.map((key) => (
                <tr key={key.id} className="border-b border-border last:border-0">
                  <td className="py-3 pr-4 text-foreground">{key.name}</td>
                  <td className="py-3 pr-4 text-muted">{formatDate(key.createdAt, "")}</td>
                  <td className="py-3 pr-4 text-muted">{formatDate(key.expiresAt, t("noExpiry"))}</td>
                  <td className="py-3 pr-4 text-muted">{formatDate(key.lastUsedAt, t("never"))}</td>
                  <td className="py-3 text-right">
                    <Button
                      variant="ghost"
                      onClick={() => revokeMutation.mutate(key.id)}
                      className="text-danger"
                    >
                      {t("revoke")}
                    </Button>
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
          className="space-y-4"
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
          <Button type="submit" className="w-full" disabled={createMutation.isPending}>
            {t("create")}
          </Button>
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
      >
        <div className="space-y-4">
          <p className="text-sm text-danger">{t("createdWarning")}</p>
          <code
            data-testid="api-key-value"
            className="block break-all rounded-lg border border-border bg-accent px-3 py-2 text-sm text-foreground"
          >
            {created?.key}
          </code>
          <div className="flex justify-end gap-2">
            <Button variant="secondary" onClick={copyKey}>
              {copied ? t("copied") : t("copy")}
            </Button>
            <Button
              onClick={() => {
                setCreated(null);
                setCopied(false);
              }}
            >
              {t("close")}
            </Button>
          </div>
        </div>
      </Dialog>
    </Card>
  );
}
