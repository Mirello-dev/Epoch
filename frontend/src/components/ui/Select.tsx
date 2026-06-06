"use client";

import * as DropdownMenu from "@radix-ui/react-dropdown-menu";
import { ChevronsDownUp, ChevronsUpDown } from "lucide-react";
import { useState } from "react";
import Key from "./Key";

export interface SelectItem {
  label: string;
  value: string;
  keyName?: string;
}

interface SelectProps {
  items: SelectItem[];
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
}

/*
  Custom dropdown built on Radix. The trigger is borderless (label + chevron);
  the menu is a square, bordered panel that opens upward and right-aligned, with
  each item showing its optional key hint on the right.
*/
export default function Select({ items, value, onChange, placeholder }: SelectProps) {
  const [open, setOpen] = useState(false);
  const current = items.find((item) => item.value === value);

  return (
    <DropdownMenu.Root open={open} onOpenChange={setOpen}>
      <DropdownMenu.Trigger className="flex min-h-11 items-center gap-2 text-secondary outline-none transition-colors hover:text-fg data-[state=open]:text-fg">
        <span>{current?.label ?? placeholder}</span>
        {open ? <ChevronsDownUp size={16} /> : <ChevronsUpDown size={16} />}
      </DropdownMenu.Trigger>
      <DropdownMenu.Portal>
        <DropdownMenu.Content
          side="top"
          align="end"
          sideOffset={8}
          collisionPadding={16}
          className="z-50 min-w-[160px] border border-border bg-background"
        >
          {items.map((item) => (
            <DropdownMenu.Item
              key={item.value}
              onSelect={() => onChange(item.value)}
              className={`flex cursor-pointer items-center justify-between gap-4 px-3 py-2 text-sm outline-none transition-colors hover:bg-element data-[highlighted]:bg-element ${
                item.value === value ? "text-fg" : "text-secondary"
              }`}
            >
              <span>{item.label}</span>
              {item.keyName && <Key keyName={item.keyName} />}
            </DropdownMenu.Item>
          ))}
        </DropdownMenu.Content>
      </DropdownMenu.Portal>
    </DropdownMenu.Root>
  );
}
