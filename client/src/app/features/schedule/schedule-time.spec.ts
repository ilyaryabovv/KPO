import { ScheduleEntry } from '../../core/fitness-api';
import {
  buildWeekColumns,
  isPastEntry,
  isRecentPastEntry,
  recentPastEntries,
  startOfWeek,
  upcomingEntries,
} from './schedule-time';

function entry(date: string, time: string, slotId = date + time): ScheduleEntry {
  return {
    slotId,
    workoutId: 'yoga',
    directionId: 'yoga',
    direction: 'Йога',
    title: 'Йога',
    description: 'Описание',
    trainerId: 'trainer-anna',
    trainer: 'Анна',
    hall: 'Зал 1',
    durationMinutes: 60,
    level: 'Лёгкий',
    audience: 'Все',
    gear: 'Коврик',
    imageUrl: '',
    date,
    time,
    capacity: 8,
    freeSeats: 4,
  };
}

describe('schedule-time', () => {
  const now = new Date(2026, 11, 2, 12, 0, 0);

  it('splits upcoming and recent past within a week', () => {
    const items = [
      entry('25.11.2026', '09:00', 'old'),
      entry('28.11.2026', '09:00', 'recent'),
      entry('02.12.2026', '10:00', 'morning'),
      entry('02.12.2026', '19:00', 'evening'),
      entry('05.12.2026', '11:00', 'future'),
    ];

    expect(upcomingEntries(items, now).map((item) => item.slotId)).toEqual(['evening', 'future']);
    expect(recentPastEntries(items, now).map((item) => item.slotId)).toEqual(['morning', 'recent']);
    expect(isPastEntry(entry('25.11.2026', '09:00'), now)).toBe(true);
    expect(isRecentPastEntry(entry('25.11.2026', '09:00'), now)).toBe(false);
  });

  it('builds a monday-based week board', () => {
    const weekStart = startOfWeek(now);
    const columns = buildWeekColumns(
      [entry('02.12.2026', '19:00', 'evening'), entry('28.11.2026', '09:00', 'recent')],
      weekStart,
      now,
    );

    expect(columns).toHaveLength(7);
    expect(columns[0].label).toBe('Пн');
    expect(columns[2].isToday).toBe(true);
    expect(columns[2].slots.map((item) => item.slotId)).toEqual(['evening']);
  });
});
