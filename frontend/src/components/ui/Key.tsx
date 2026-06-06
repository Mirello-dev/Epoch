interface KeyProps {
  keyName: string;
  red?: boolean;
}

// Small square monospace key-hint badge. A compound hint like "Alt+L" is split
// on "+" and rendered as several adjacent badges.
export default function Key({ keyName, red = false }: KeyProps) {
  const parts = keyName.split("+");
  return (
    <span className="flex shrink-0 items-center gap-0.5">
      {parts.map((part, index) => (
        <kbd
          key={index}
          className={`inline-flex items-center px-1.5 py-0.5 font-mono text-[13px] capitalize leading-none ${
            red ? "bg-danger-bg text-danger" : "bg-element text-secondary"
          }`}
        >
          {part}
        </kbd>
      ))}
    </span>
  );
}
