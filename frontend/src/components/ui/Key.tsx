interface KeyProps {
  keyName: string;
  red?: boolean;
}

// Small square monospace key-hint badge. A compound hint like "Alt+L" is split
// on "+" and rendered as several adjacent badges.
export default function Key({ keyName, red = false }: KeyProps) {
  const parts = keyName.split("+");
  return (
    <span className="flex items-center gap-0.5">
      {parts.map((part, index) => (
        <kbd
          key={index}
          className={`font-mono text-[13px] capitalize leading-none ${
            red ? "bg-danger-bg text-danger" : "bg-element text-secondary"
          }`}
          style={{ padding: "2px 6px" }}
        >
          {part}
        </kbd>
      ))}
    </span>
  );
}
