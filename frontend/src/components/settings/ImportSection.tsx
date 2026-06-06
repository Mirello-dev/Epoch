"use client";

import { useRef, useState } from "react";
import { useTranslations } from "next-intl";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { fetchImportProviders, runImport } from "@/lib/import";
import { useToast } from "@/components/ui/Toast";
import { useErrorText } from "@/hooks/useErrorText";
import SettingsSection, { FieldLabel } from "./SettingsSection";
import Button from "@/components/ui/Button";
import Input from "@/components/ui/Input";
import Select from "@/components/ui/Select";

export default function ImportSection() {
  const t = useTranslations("settings.import");
  const queryClient = useQueryClient();
  const toast = useToast();
  const errorText = useErrorText();

  const { data: providers = [] } = useQuery({
    queryKey: ["importProviders"],
    queryFn: fetchImportProviders,
  });

  const [providerId, setProviderId] = useState("");
  const [file, setFile] = useState<File | null>(null);
  const [apiKey, setApiKey] = useState("");
  const fileInputRef = useRef<HTMLInputElement>(null);

  // Default to the first provider once the list loads.
  const selected = providers.find((p) => p.id === providerId) ?? providers[0];

  const importMutation = useMutation({
    mutationFn: () =>
      runImport({
        providerId: selected!.id,
        file: selected!.sourceType === "file" ? file : undefined,
        apiKey: selected!.sourceType === "api" ? apiKey : undefined,
      }),
    onSuccess: (result) => {
      toast.success(t("success", { imported: result.imported, skipped: result.skipped }));
      result.warnings.forEach((warning) => toast.error(warning));
      // The server recomputes the timeline during the import, so refresh the
      // dashboard to show the new totals.
      queryClient.invalidateQueries({ queryKey: ["dashboard"] });
      setFile(null);
      setApiKey("");
      if (fileInputRef.current) fileInputRef.current.value = "";
    },
    onError: (error) => toast.error(errorText(error)),
  });

  if (providers.length === 0) {
    return null;
  }

  const accept = (selected?.acceptedFormats ?? []).map((f) => `.${f}`).join(",");
  const canSubmit =
    selected != null &&
    !importMutation.isPending &&
    (selected.sourceType === "file" ? file != null : apiKey.trim().length > 0);

  return (
    <SettingsSection title={t("title")}>
      <p className="text-sm text-secondary">{t("description")}</p>

      <div>
        <FieldLabel>{t("provider")}</FieldLabel>
        <Select
          items={providers.map((p) => ({ label: p.name, value: p.id }))}
          value={selected?.id ?? ""}
          onChange={setProviderId}
          placeholder={t("providerPlaceholder")}
        />
      </div>

      {selected?.sourceType === "file" ? (
        <div className="flex flex-wrap items-center gap-6">
          <input
            ref={fileInputRef}
            type="file"
            accept={accept}
            className="hidden"
            onChange={(e) => setFile(e.target.files?.[0] ?? null)}
          />
          <Button text={t("chooseFile")} keyName="f" onClick={() => fileInputRef.current?.click()} />
          <span className="text-sm text-muted">{file ? file.name : t("noFile")}</span>
        </div>
      ) : (
        <div className="max-w-sm">
          <FieldLabel htmlFor="import-api-key">{t("apiKey")}</FieldLabel>
          <Input
            id="import-api-key"
            value={apiKey}
            onChange={(e) => setApiKey(e.target.value)}
            placeholder={t("apiKeyPlaceholder")}
          />
        </div>
      )}

      <div>
        <Button
          text={importMutation.isPending ? t("importing") : t("import")}
          keyName="i"
          disabled={!canSubmit}
          onClick={() => importMutation.mutate()}
        />
      </div>
    </SettingsSection>
  );
}
