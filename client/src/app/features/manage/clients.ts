import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { ClientRow, FitnessApi } from '../../core/fitness-api';
import { SessionStore } from '../../core/session';

@Component({
  selector: 'app-clients',
  imports: [RouterLink],
  templateUrl: './clients.html',
})
export class ClientsPage {
  private readonly api = inject(FitnessApi);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly session = inject(SessionStore);

  readonly items = signal<ClientRow[]>([]);

  constructor() {
    if (this.session.role() === 'staff') {
      this.api
        .clients()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe((items) => this.items.set(items));
    }
  }
}
