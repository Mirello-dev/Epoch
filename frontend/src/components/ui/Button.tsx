"use client";

import { forwardRef, type ButtonHTMLAttributes } from "react";
import Key from "./Key";

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  text?: string;
  keyName?: string;
  red?: boolean;
}

/*
  The signature button: no box, no border, no fill — just an optional key badge
  followed by text. Resting state is the secondary text colour; hover lightens
  to the primary text colour. A `red` variant is used for destructive actions.
*/
const Button = forwardRef<HTMLButtonElement, ButtonProps>(
  ({ text, keyName, red = false, children, className = "", type = "button", ...props }, ref) => (
    <button
      ref={ref}
      type={type}
      className={`inline-flex min-h-11 items-center gap-2 bg-transparent transition-colors disabled:cursor-not-allowed disabled:opacity-50 ${
        red ? "text-danger hover:opacity-80" : "text-secondary hover:text-fg"
      } ${className}`}
      {...props}
    >
      {keyName && <Key keyName={keyName} red={red} />}
      {text ?? children}
    </button>
  ),
);

Button.displayName = "Button";

export default Button;
