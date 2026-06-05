import type { ReactNode } from "react";

// Shared section frame for the single-column settings page: an 18px title above
// the section's content.
export default function SettingsSection({
  title,
  children,
}: {
  title: string;
  children: ReactNode;
}) {
  return (
    <section className="flex flex-col gap-4">
      <h2 className="text-lg font-medium text-fg">{title}</h2>
      {children}
    </section>
  );
}

export function FieldLabel({ htmlFor, children }: { htmlFor?: string; children: ReactNode }) {
  return (
    <label htmlFor={htmlFor} className="mb-1.5 block text-sm text-secondary">
      {children}
    </label>
  );
}
