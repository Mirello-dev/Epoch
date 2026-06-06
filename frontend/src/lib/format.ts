export interface Duration {
  hours: number;
  minutes: number;
}

/** Splits a second count into whole hours and minutes for display. */
export function splitDuration(totalSeconds: number): Duration {
  const totalMinutes = Math.floor(totalSeconds / 60);
  return {
    hours: Math.floor(totalMinutes / 60),
    minutes: totalMinutes % 60,
  };
}

export function toMinutes(totalSeconds: number): number {
  return Math.round(totalSeconds / 60);
}

export function percentage(value: number, total: number): number {
  if (total <= 0) {
    return 0;
  }
  return Math.round((value / total) * 100);
}
