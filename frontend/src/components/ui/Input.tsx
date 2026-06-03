"use client";

import { forwardRef, type InputHTMLAttributes } from "react";

const Input = forwardRef<HTMLInputElement, InputHTMLAttributes<HTMLInputElement>>(
  ({ className = "", ...props }, ref) => (
    <input
      ref={ref}
      className={`min-h-11 w-full rounded-lg border border-border bg-card px-3 text-sm text-card-foreground outline-none transition placeholder:text-muted focus-visible:border-primary focus-visible:ring-2 focus-visible:ring-primary/40 ${className}`}
      {...props}
    />
  ),
);

Input.displayName = "Input";

export default Input;
