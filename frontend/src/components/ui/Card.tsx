import type { HTMLAttributes, LabelHTMLAttributes } from "react";

export function Card({ className = "", ...props }: HTMLAttributes<HTMLDivElement>) {
  return (
    <div
      className={`rounded-xl border border-border bg-card p-5 text-card-foreground shadow-sm ${className}`}
      {...props}
    />
  );
}

export function FieldLabel({ className = "", ...props }: LabelHTMLAttributes<HTMLLabelElement>) {
  return (
    <label className={`mb-1.5 block text-sm font-medium text-foreground ${className}`} {...props} />
  );
}
