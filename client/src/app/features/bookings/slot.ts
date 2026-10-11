import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FitnessApi, ScheduleEntry, bookingMessage } from '../../core/fitness-api';
import { SessionStore } from '../../core/session';

@Component({
  selector: 'app-slot',
  imports: [RouterLink],
  templateUrl: './slot.html',
})
export class SlotPage {
  private readonly api = inject(FitnessApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly session = inject(SessionStore);

  readonly entry = signal<ScheduleEntry | null>(null);
  readonly missing = signal(false);
  readonly failed = signal(false);
  readonly message = signal('');
  readonly busy = signal(false);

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

  book(): void {
    const entry = this.entry();
    if (!entry || this.session.role() === 'staff') {
      return;
    }
    if (!this.session.token()) {
      void this.router.navigate(['/login'], {
        queryParams: { returnUrl: `/slots/${entry.slotId}` },
      });
      return;
    }

    this.busy.set(true);
    this.message.set('');
    this.api
      .book(entry.slotId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => void this.router.navigate(['/bookings']),
        error: (error: HttpErrorResponse) => {
          this.busy.set(false);
          this.message.set(bookingMessage(error));
          this.load(entry.slotId);
        },
      });
  }

  private load(id: string): void {
    this.api
      .slot(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (entry) => {
          this.entry.set(entry);
          this.missing.set(false);
        },
        error: (error: HttpErrorResponse) => {
          this.entry.set(null);
          this.missing.set(error.status === 404);
          this.failed.set(error.status !== 404);
        },
      });
  }
}
