import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { FitnessApi, TrainerCard } from '../../core/fitness-api';

@Component({
  selector: 'app-trainers',
  imports: [RouterLink],
  templateUrl: './trainers.html',
})
export class TrainersPage {
  private readonly api = inject(FitnessApi);
  readonly items = signal<TrainerCard[] | null>(null);
  readonly failed = signal(false);

  constructor() {
    this.api
      .trainers()
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (items) => this.items.set(items),
        error: () => this.failed.set(true),
      });
  }
}
