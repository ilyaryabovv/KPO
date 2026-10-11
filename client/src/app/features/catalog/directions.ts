import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { DirectionCard, FitnessApi } from '../../core/fitness-api';

@Component({
  selector: 'app-directions',
  imports: [RouterLink],
  templateUrl: './directions.html',
})
export class DirectionsPage {
  private readonly api = inject(FitnessApi);
  readonly items = signal<DirectionCard[] | null>(null);
  readonly failed = signal(false);

  constructor() {
    this.api
      .directions()
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (items) => this.items.set(items),
        error: () => this.failed.set(true),
      });
  }
}
