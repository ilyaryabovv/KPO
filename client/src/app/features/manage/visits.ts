import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { FitnessApi, VisitRow, VisitSlotCard } from '../../core/fitness-api';
import { SessionStore } from '../../core/session';

@Component({
  selector: 'app-visits',
  imports: [RouterLink],
  templateUrl: './visits.html',
})
export class VisitsPage {
  private readonly api = inject(FitnessApi);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly session = inject(SessionStore);

  readonly board = signal<VisitSlotCard[]>([]);
  readonly selectedDate = signal('');
  readonly slotId = signal('');
  readonly visits = signal<VisitRow[]>([]);
  readonly message = signal('');
  readonly failed = signal(false);

  readonly days = computed(() => {
    const dates = [...new Set(this.board().map((item) => item.date))];
    return dates;
  });

  readonly daySlots = computed(() =>
    this.board().filter((item) => item.date === this.selectedDate()),
  );

  readonly selectedSlot = computed(
    () => this.board().find((item) => item.slotId === this.slotId()) ?? null,
  );

  readonly markedCount = computed(() => this.visits().filter((item) => item.visited).length);

  constructor() {
    if (this.session.role() === 'staff') {
      this.refreshBoard();
    }
  }

  chooseDay(date: string): void {
    this.selectedDate.set(date);
    this.message.set('');
    const first = this.board().find((item) => item.date === date);
    if (first) {
      this.load(first.slotId);
    } else {
      this.slotId.set('');
      this.visits.set([]);
    }
  }

  chooseSlot(slotId: string): void {
    this.message.set('');
    this.load(slotId);
  }

  mark(clientId: string): void {
    this.api
      .markVisit(this.slotId(), clientId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.message.set('Посещение отмечено.');
          this.refreshBoard(this.slotId());
        },
        error: (error: HttpErrorResponse) => {
          this.message.set(
            error.status === 409 ? 'Это посещение уже отмечено.' : 'Отметить посещение не удалось.',
          );
        },
      });
  }

  private refreshBoard(keepSlotId?: string): void {
    this.api
      .visitBoard()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => {
          this.board.set(items);
          this.failed.set(false);
          const preferred =
            (keepSlotId && items.find((item) => item.slotId === keepSlotId)) ||
            items.find((item) => item.visited < item.booked) ||
            items[0];
          if (!preferred) {
            this.selectedDate.set('');
            this.slotId.set('');
            this.visits.set([]);
            return;
          }
          this.selectedDate.set(preferred.date);
          this.load(preferred.slotId);
        },
        error: () => this.failed.set(true),
      });
  }

  private load(slotId: string): void {
    this.slotId.set(slotId);
    this.api
      .visits(slotId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((items) => this.visits.set(items));
  }
}
