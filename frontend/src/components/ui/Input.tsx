"use client";

import { forwardRef, type InputHTMLAttributes, type ReactNode } from "react";

interface InputProps extends InputHTMLAttributes<HTMLInputElement> {
  icon?: ReactNode;
}

/*
  Flat input container with a 1px border and one of the few rounded corners in
  the system (12px) — a deliberate contrast to the square containers. An
  optional leading icon sits left of a borderless, transparent field.
*/
const Input = forwardRef<HTMLInputElement, InputProps>(
  ({ icon, className = "", ...props }, ref) => (
    <div className="flex h-11 w-full items-center gap-2 rounded-xl border border-border bg-transparent px-3">
      {icon && <span className="flex size-4 items-center justify-center text-fg">{icon}</span>}
      <input
        ref={ref}
        suppressHydrationWarning
        className={`h-full w-full bg-transparent text-sm text-fg outline-none placeholder:text-muted ${className}`}
        {...props}
      />
    </div>
  ),
);

Input.displayName = "Input";

export default Input;
