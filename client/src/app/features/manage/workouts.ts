import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DirectionCard, FitnessApi, WorkoutRow } from '../../core/fitness-api';
import { SessionStore } from '../../core/session';

const halls = ['Зал 1', 'Зал 2', 'Зал 3'];

@Component({
  selector: 'app-workouts',
  imports: [FormsModule, RouterLink],
  templateUrl: './workouts.html',
})
export class WorkoutsPage {
  private readonly api = inject(FitnessApi);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly session = inject(SessionStore);
  readonly halls = halls;

  readonly items = signal<WorkoutRow[]>([]);
  readonly directions = signal<DirectionCard[]>([]);
  readonly editId = signal<string | null>(null);
  readonly title = signal('');
  readonly description = signal('');
  readonly directionId = signal('');
  readonly hall = signal('Зал 1');
  readonly duration = signal(60);
  readonly level = signal('Лёгкий');
  readonly audience = signal('');
  readonly gear = signal('');
  readonly message = signal('');

  constructor() {
    if (this.session.role() === 'trainer') {
      this.api
        .directions()
        .pipe(takeUntilDestroyed())
        .subscribe((items) => {
          this.directions.set(items);
          if (!this.directionId() && items.length > 0) {
            this.applyDirection(items[0].id);
          }
        });
      this.reload();
    }
  }

  applyDirection(id: string): void {
    this.directionId.set(id);
    const direction = this.directions().find((item) => item.id === id);
    if (!direction || this.editId()) {
      return;
    }
    this.audience.set(direction.defaultAudience);
    this.gear.set(direction.defaultGear);
  }

  edit(item: WorkoutRow): void {
    this.editId.set(item.id);
    this.title.set(item.title);
    this.description.set(item.description);
    this.directionId.set(item.directionId);
    this.hall.set(item.hall);
    this.duration.set(item.durationMinutes);
    this.level.set(item.level || 'Лёгкий');
    this.audience.set(item.audience);
    this.gear.set(item.gear);
    this.message.set('');
  }

  cancelEdit(): void {
    this.resetForm();
  }

  save(): void {
    this.message.set('');
    this.api
      .saveWorkout(
        {
          title: this.title().trim(),
          description: this.description().trim(),
          hall: this.hall(),
          durationMinutes: Number(this.duration()),
          directionId: this.directionId(),
          level: this.level().trim(),
          audience: this.audience().trim(),
          gear: this.gear().trim(),
        },
        this.editId() ?? undefined,
      )
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.resetForm();
          this.message.set('Тренировка сохранена.');
          this.reload();
        },
        error: () => this.message.set('Не удалось сохранить тренировку.'),
      });
  }

  remove(id: string): void {
    this.api
      .deleteWorkout(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          if (this.editId() === id) {
            this.resetForm();
          }
          this.reload();
        },
        error: (error: HttpErrorResponse) => {
          this.message.set(
            error.status === 409
              ? 'Тренировку нельзя удалить: на неё есть слоты.'
              : 'Не удалось удалить тренировку.',
          );
        },
      });
  }

  private resetForm(): void {
    this.editId.set(null);
    this.title.set('');
    this.description.set('');
    this.hall.set('Зал 1');
    this.duration.set(60);
    this.level.set('Лёгкий');
    const first = this.directions()[0];
    if (first) {
      this.applyDirection(first.id);
    } else {
      this.directionId.set('');
      this.audience.set('');
      this.gear.set('');
    }
  }

  private reload(): void {
    this.api
      .workouts()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((items) => this.items.set(items));
  }
}
