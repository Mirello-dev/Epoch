"use client";

import { forwardRef, useRef, type ButtonHTMLAttributes } from "react";
import { useKeybind } from "@/hooks/useKeybind";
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

  When a keyName is given, the shown hint is wired to an actual click so every
  badge is functional. "enter" is left to native handling (form submit / button
  activation) to avoid double-firing, and the aria-hidden check keeps background
  buttons inert while a modal dialog is open.
*/
const Button = forwardRef<HTMLButtonElement, ButtonProps>(
  ({ text, keyName, red = false, children, className = "", type = "button", ...props }, ref) => {
    const innerRef = useRef<HTMLButtonElement>(null);

    function setRef(node: HTMLButtonElement | null) {
      innerRef.current = node;
      if (typeof ref === "function") ref(node);
      else if (ref) ref.current = node;
    }

    useKeybind(
      keyName ?? "",
      () => {
        const el = innerRef.current;
        if (el && !el.closest('[aria-hidden="true"]')) el.click();
      },
      { enabled: Boolean(keyName) && keyName?.toLowerCase() !== "enter" },
    );

    return (
      <button
        ref={setRef}
        type={type}
        className={`inline-flex min-h-11 items-center gap-2 bg-transparent transition-colors disabled:cursor-not-allowed disabled:opacity-50 ${
          red ? "text-danger hover:opacity-80" : "text-secondary hover:text-fg"
        } ${className}`}
        {...props}
      >
        {keyName && <Key keyName={keyName} red={red} />}
        {text ?? children}
      </button>
    );
  },
);

Button.displayName = "Button";

export default Button;
