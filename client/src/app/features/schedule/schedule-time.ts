import { ScheduleEntry } from '../../core/fitness-api';

const dayNames = ['Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб', 'Вс'];
const msDay = 24 * 60 * 60 * 1000;

export type ScheduleView = 'list' | 'week';

export interface WeekDayColumn {
  key: string;
  label: string;
  dateLabel: string;
  isToday: boolean;
  isPastDay: boolean;
  slots: ScheduleEntry[];
}

export function parseSlotStart(date: string, time: string): Date | null {
  const day = /^(\d{2})\.(\d{2})\.(\d{4})$/.exec(date.trim());
  const clock = /^(\d{2}):(\d{2})$/.exec(time.trim());
  if (!day || !clock) {
    return null;
  }

  return new Date(
    Number(day[3]),
    Number(day[2]) - 1,
    Number(day[1]),
    Number(clock[1]),
    Number(clock[2]),
    0,
    0,
  );
}

export function compareEntries(a: ScheduleEntry, b: ScheduleEntry): number {
  const left = parseSlotStart(a.date, a.time)?.getTime() ?? 0;
  const right = parseSlotStart(b.date, b.time)?.getTime() ?? 0;
  return left - right;
}

export function isPastEntry(entry: ScheduleEntry, now = new Date()): boolean {
  const start = parseSlotStart(entry.date, entry.time);
  return !!start && start.getTime() < now.getTime();
}

export function isRecentPastEntry(entry: ScheduleEntry, now = new Date()): boolean {
  const start = parseSlotStart(entry.date, entry.time);
  if (!start || start.getTime() >= now.getTime()) {
    return false;
  }
  return start.getTime() >= now.getTime() - 7 * msDay;
}

export function upcomingEntries(entries: ScheduleEntry[], now = new Date()): ScheduleEntry[] {
  return entries.filter((entry) => !isPastEntry(entry, now)).sort(compareEntries);
}

export function recentPastEntries(entries: ScheduleEntry[], now = new Date()): ScheduleEntry[] {
  return entries
    .filter((entry) => isRecentPastEntry(entry, now))
    .sort((a, b) => compareEntries(b, a));
}

export function startOfWeek(date: Date): Date {
  const start = new Date(date.getFullYear(), date.getMonth(), date.getDate());
  const mondayOffset = (start.getDay() + 6) % 7;
  start.setDate(start.getDate() - mondayOffset);
  return start;
}

export function addDays(date: Date, days: number): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate() + days);
}

export function formatDayKey(date: Date): string {
  const dd = String(date.getDate()).padStart(2, '0');
  const mm = String(date.getMonth() + 1).padStart(2, '0');
  return `${dd}.${mm}.${date.getFullYear()}`;
}

export function weekLabel(weekStart: Date): string {
  const end = addDays(weekStart, 6);
  return `${formatDayKey(weekStart)} — ${formatDayKey(end)}`;
}

export function buildWeekColumns(
  entries: ScheduleEntry[],
  weekStart: Date,
  now = new Date(),
): WeekDayColumn[] {
  const byDate = new Map<string, ScheduleEntry[]>();
  for (const entry of entries) {
    const start = parseSlotStart(entry.date, entry.time);
    if (!start) {
      continue;
    }
    if (start.getTime() < now.getTime() - 7 * msDay) {
      continue;
    }
    const bucket = byDate.get(entry.date) ?? [];
    bucket.push(entry);
    byDate.set(entry.date, bucket);
  }

  return Array.from({ length: 7 }, (_, index) => {
    const day = addDays(weekStart, index);
    const key = formatDayKey(day);
    const slots = (byDate.get(key) ?? []).slice().sort(compareEntries);
    const dayStart = new Date(day.getFullYear(), day.getMonth(), day.getDate());
    const todayStart = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    return {
      key,
      label: dayNames[index],
      dateLabel: key,
      isToday: dayStart.getTime() === todayStart.getTime(),
      isPastDay: dayStart.getTime() < todayStart.getTime(),
      slots,
    };
  });
}

export function minWeekOffset(now = new Date()): number {
  const thisWeek = startOfWeek(now).getTime();
  const oldest = startOfWeek(new Date(now.getTime() - 7 * msDay)).getTime();
  return Math.round((oldest - thisWeek) / (7 * msDay));
}
