import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { FitnessApi, OwnBooking } from '../../core/fitness-api';
import { SessionStore } from '../../core/session';

@Component({
  selector: 'app-bookings',
  imports: [RouterLink],
  templateUrl: './bookings.html',
})
export class BookingsPage {
  private readonly api = inject(FitnessApi);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly session = inject(SessionStore);

  readonly bookings = signal<OwnBooking[] | null>(null);
  readonly failed = signal(false);
  readonly message = signal('');

  constructor() {
    this.refresh();
  }

  cancel(slotId: string): void {
    if (!this.session.token()) {
      return;
    }

    this.message.set('');
    this.api
      .cancel(slotId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.message.set('Запись отменена, место снова свободно.');
          this.refresh();
        },
        error: () => this.message.set('Эту запись отменить не удалось.'),
      });
  }

  private refresh(): void {
    if (!this.session.token()) {
      this.bookings.set(null);
      return;
    }

    this.api
      .ownBookings()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (items) => {
          this.bookings.set(items);
          this.failed.set(false);
        },
        error: (error: HttpErrorResponse) => {
          if (error.status === 401) {
            this.session.leave();
          }
          this.failed.set(true);
        },
      });
  }
}
