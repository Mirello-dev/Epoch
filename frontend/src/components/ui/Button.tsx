"use client";

import { Slot } from "@radix-ui/react-slot";
import { forwardRef, type ButtonHTMLAttributes } from "react";

type Variant = "primary" | "secondary" | "ghost" | "danger";

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: Variant;
  asChild?: boolean;
}

const variants: Record<Variant, string> = {
  primary: "bg-primary text-primary-foreground hover:opacity-90",
  secondary: "border border-border bg-card text-card-foreground hover:bg-accent",
  ghost: "text-foreground hover:bg-accent",
  danger: "bg-danger text-white hover:opacity-90",
};

// Minimum 44px tall to satisfy the touch-target requirement on all viewports.
const base =
  "inline-flex min-h-11 items-center justify-center gap-2 rounded-lg px-4 text-sm font-medium transition disabled:cursor-not-allowed disabled:opacity-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-primary";

const Button = forwardRef<HTMLButtonElement, ButtonProps>(
  ({ variant = "primary", asChild = false, className = "", ...props }, ref) => {
    const Component = asChild ? Slot : "button";
    return (
      <Component ref={ref} className={`${base} ${variants[variant]} ${className}`} {...props} />
    );
  },
);

Button.displayName = "Button";

export default Button;
