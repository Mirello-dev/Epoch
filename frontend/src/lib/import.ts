import { apiFetch, apiUpload } from "./api";
import type { ImportProvider, ImportProvidersResponse, ImportResult } from "./types";

export async function fetchImportProviders(): Promise<ImportProvider[]> {
  const response = await apiFetch<ImportProvidersResponse>("/import/providers");
  return response.providers;
}

export interface RunImportArgs {
  providerId: string;
  file?: File | null;
  apiKey?: string;
  format?: string;
}

export function runImport({ providerId, file, apiKey, format }: RunImportArgs): Promise<ImportResult> {
  const form = new FormData();
  if (file) form.append("file", file);
  if (apiKey) form.append("apiKey", apiKey);
  if (format) form.append("format", format);
  return apiUpload<ImportResult>(`/import/${providerId}`, form);
}
