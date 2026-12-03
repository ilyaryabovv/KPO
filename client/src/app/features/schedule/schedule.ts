import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { DirectionCard, FitnessApi, ScheduleEntry, TrainerCard } from '../../core/fitness-api';
import {
  ScheduleView,
  buildWeekColumns,
  isPastEntry,
  minWeekOffset,
  recentPastEntries,
  startOfWeek,
  upcomingEntries,
  weekLabel,
  addDays,
} from './schedule-time';
import { SessionStore } from '../../core/session';

@Component({
  selector: 'app-schedule',
  imports: [RouterLink, FormsModule],
  templateUrl: './schedule.html',
})
export class SchedulePage {
  private readonly api = inject(FitnessApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly session = inject(SessionStore);

  readonly entries = signal<ScheduleEntry[] | null>(null);
  readonly directions = signal<DirectionCard[]>([]);
  readonly trainers = signal<TrainerCard[]>([]);
  readonly bookedSlotIds = signal<ReadonlySet<string>>(new Set());
  readonly failed = signal(false);
  readonly directionId = signal('');
  readonly trainerId = signal('');
  readonly freeOnly = signal(false);
  readonly view = signal<ScheduleView>('list');
  readonly weekOffset = signal(0);

  readonly hasFilters = computed(
    () => !!this.directionId() || !!this.trainerId() || this.freeOnly(),
  );

  readonly upcoming = computed(() => {
    const items = this.entries();
    return items ? upcomingEntries(items) : [];
  });

  readonly pastWeek = computed(() => {
    const items = this.entries();
    return items ? recentPastEntries(items) : [];
  });

  readonly weekStart = computed(() => addDays(startOfWeek(new Date()), this.weekOffset() * 7));

  readonly weekTitle = computed(() => weekLabel(this.weekStart()));

  readonly weekDays = computed(() => {
    const items = this.entries();
    return items ? buildWeekColumns(items, this.weekStart()) : [];
  });

  readonly canGoPrevWeek = computed(() => this.weekOffset() > minWeekOffset());

  constructor() {
    this.api
      .directions()
      .pipe(takeUntilDestroyed())
      .subscribe((items) => this.directions.set(items));
    this.api
      .trainers()
      .pipe(takeUntilDestroyed())
      .subscribe((items) => this.trainers.set(items));

    this.loadBookings();

    this.route.queryParamMap.pipe(takeUntilDestroyed()).subscribe((params) => {
      this.directionId.set(params.get('directionId') ?? '');
      this.trainerId.set(params.get('trainerId') ?? '');
      this.freeOnly.set(params.get('freeOnly') === 'true');
      this.view.set(params.get('view') === 'week' ? 'week' : 'list');
      const week = Number(params.get('week') ?? '0');
      this.weekOffset.set(Number.isFinite(week) ? Math.trunc(week) : 0);
      this.reload();
    });
  }

  isBooked(slotId: string): boolean {
    return this.bookedSlotIds().has(slotId);
  }

  isPast(entry: ScheduleEntry): boolean {
    return isPastEntry(entry);
  }

  setView(view: ScheduleView): void {
    void this.router.navigate([], {
      queryParams: { view: view === 'list' ? null : view },
      queryParamsHandling: 'merge',
    });
  }

  shiftWeek(delta: number): void {
    const next = this.weekOffset() + delta;
    if (next < minWeekOffset()) {
      return;
    }
    void this.router.navigate([], {
      queryParams: { week: next === 0 ? null : next, view: 'week' },
      queryParamsHandling: 'merge',
    });
  }

  apply(): void {
    void this.router.navigate([], {
      queryParams: {
        directionId: this.directionId() || null,
        trainerId: this.trainerId() || null,
        freeOnly: this.freeOnly() ? true : null,
      },
      queryParamsHandling: 'merge',
    });
  }

  clear(): void {
    this.directionId.set('');
    this.trainerId.set('');
    this.freeOnly.set(false);
    this.apply();
  }

  private loadBookings(): void {
    if (!this.session.token() || this.session.role() !== 'client') {
      this.bookedSlotIds.set(new Set());
      return;
    }

    this.api
      .ownBookings()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => this.bookedSlotIds.set(new Set(items.map((item) => item.slotId))),
        error: () => this.bookedSlotIds.set(new Set()),
      });
  }

  private reload(): void {
    this.failed.set(false);
    this.api
      .schedule({
        directionId: this.directionId() || undefined,
        trainerId: this.trainerId() || undefined,
        freeOnly: this.freeOnly() || undefined,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => this.entries.set(items),
        error: () => this.failed.set(true),
      });
  }
}
