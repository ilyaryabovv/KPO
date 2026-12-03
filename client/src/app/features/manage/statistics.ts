import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { FitnessApi, StatRow } from '../../core/fitness-api';
import { SessionStore } from '../../core/session';

@Component({
  selector: 'app-statistics',
  imports: [RouterLink],
  templateUrl: './statistics.html',
})
export class StatisticsPage {
  private readonly api = inject(FitnessApi);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly session = inject(SessionStore);

  readonly rows = signal<StatRow[]>([]);
  readonly direction = signal('');

  readonly directions = computed(() =>
    [
      ...new Set(
        this.rows()
          .map((row) => row.direction)
          .filter(Boolean),
      ),
    ].sort(),
  );

  readonly visible = computed(() => {
    const selected = this.direction();
    const rows = this.rows();
    return selected ? rows.filter((row) => row.direction === selected) : rows;
  });

  readonly totalVisits = computed(() => this.visible().reduce((sum, row) => sum + row.visits, 0));

  readonly totalBookings = computed(() =>
    this.visible().reduce((sum, row) => sum + row.bookings, 0),
  );

  readonly rate = computed(() => {
    const bookings = this.totalBookings();
    if (bookings === 0) {
      return 0;
    }
    return Math.round((100 * this.totalVisits()) / bookings);
  });

  constructor() {
    if (this.session.role() === 'staff') {
      this.api
        .statistics()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe((rows) => this.rows.set(rows));
    }
  }

  setDirection(value: string): void {
    this.direction.set(value);
  }

  rateOf(row: StatRow): number {
    if (row.bookings <= 0) {
      return 0;
    }
    return Math.round((100 * row.visits) / row.bookings);
  }
}
