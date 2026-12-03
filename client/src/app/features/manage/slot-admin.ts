import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { FitnessApi, ScheduleEntry, WorkoutRow } from '../../core/fitness-api';
import { parseSlotStart } from '../schedule/schedule-time';
import { SessionStore } from '../../core/session';

@Component({
  selector: 'app-slot-admin',
  imports: [FormsModule, RouterLink],
  templateUrl: './slot-admin.html',
})
export class SlotAdminPage {
  private readonly api = inject(FitnessApi);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly session = inject(SessionStore);

  readonly workouts = signal<WorkoutRow[]>([]);
  readonly slots = signal<ScheduleEntry[]>([]);
  readonly editId = signal<string | null>(null);
  readonly workoutId = signal('');
  readonly date = signal('');
  readonly time = signal('');
  readonly capacity = signal(8);
  readonly message = signal('');

  constructor() {
    if (this.session.role() === 'trainer') {
      this.reload();
    }
  }

  edit(item: ScheduleEntry): void {
    this.editId.set(item.slotId);
    this.workoutId.set(item.workoutId);
    this.date.set(item.date);
    this.time.set(item.time);
    this.capacity.set(item.capacity);
    this.message.set('');
  }

  cancelEdit(): void {
    this.editId.set(null);
    this.date.set('');
    this.time.set('');
    this.capacity.set(8);
  }

  save(): void {
    this.message.set('');
    const date = this.date().trim();
    const time = this.time().trim();
    const start = parseSlotStart(date, time);
    if (!start) {
      this.message.set('Укажите дату и время в формате 30.11.2026 и 19:00.');
      return;
    }
    if (start.getTime() <= Date.now()) {
      this.message.set('Нельзя поставить слот на прошедшие дату и время.');
      return;
    }

    this.api
      .saveSlot(
        {
          workoutId: this.workoutId(),
          date,
          time,
          capacity: Number(this.capacity()),
        },
        this.editId() ?? undefined,
      )
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          const updated = !!this.editId();
          this.cancelEdit();
          this.message.set(updated ? 'Слот обновлён.' : 'Слот добавлен в расписание.');
          this.reload();
        },
        error: () =>
          this.message.set(
            'Не удалось сохранить слот. Проверьте тренировку, дату, время и число мест.',
          ),
      });
  }

  remove(id: string): void {
    this.api
      .deleteSlot(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          if (this.editId() === id) {
            this.cancelEdit();
          }
          this.reload();
        },
        error: (error: HttpErrorResponse) => {
          this.message.set(
            error.status === 409
              ? 'Слот нельзя удалить: на него есть записи или посещения.'
              : 'Не удалось удалить слот.',
          );
        },
      });
  }

  private reload(): void {
    const trainerId = this.session.trainerId() || undefined;
    this.api
      .workouts()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((items) => {
        this.workouts.set(items);
        if (!this.workoutId() && items.length > 0) {
          this.workoutId.set(items[0].id);
        }
      });
    this.api
      .schedule({ trainerId })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((items) => this.slots.set(items));
  }
}
