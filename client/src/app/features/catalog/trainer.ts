import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FitnessApi, TrainerPage } from '../../core/fitness-api';

@Component({
  selector: 'app-trainer',
  imports: [RouterLink],
  templateUrl: './trainer.html',
})
export class TrainerDetailPage {
  private readonly api = inject(FitnessApi);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  readonly page = signal<TrainerPage | null>(null);
  readonly missing = signal(false);
  readonly failed = signal(false);

  constructor() {
    this.route.paramMap.pipe(takeUntilDestroyed()).subscribe((params) => {
      const id = params.get('id');
      if (!id) {
        this.missing.set(true);
        return;
      }
      this.load(id);
    });
  }

  private load(id: string): void {
    this.failed.set(false);
    this.api
      .trainer(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (page) => {
          this.page.set(page);
          this.missing.set(false);
        },
        error: (error) => {
          this.page.set(null);
          this.missing.set(error.status === 404);
          this.failed.set(error.status !== 404);
        },
      });
  }
}
