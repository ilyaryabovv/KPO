import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FitnessApi, ScheduleEntry } from './fitness-api';

@Component({
  selector: 'app-schedule',
  imports: [RouterLink],
  templateUrl: './schedule.html',
})
export class SchedulePage {
  private readonly api = inject(FitnessApi);

  readonly entries = signal<ScheduleEntry[] | null>(null);
  readonly failed = signal(false);

  constructor() {
    this.api
      .schedule()
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (items) => this.entries.set(items),
        error: () => this.failed.set(true),
      });
  }
}
