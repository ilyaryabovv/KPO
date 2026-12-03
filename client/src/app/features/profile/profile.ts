import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { FitnessApi } from '../../core/fitness-api';
import { SessionStore } from '../../core/session';

@Component({
  selector: 'app-profile',
  imports: [FormsModule, RouterLink],
  templateUrl: './profile.html',
})
export class ProfilePage {
  private readonly api = inject(FitnessApi);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly session = inject(SessionStore);

  readonly name = signal(this.session.clientName() ?? '');
  readonly message = signal('');
  readonly failed = signal(false);

  save(): void {
    this.message.set('');
    this.failed.set(false);
    this.api
      .updateProfile(this.name().trim())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (profile) => {
          this.session.rename(profile.name);
          this.name.set(profile.name);
          this.message.set('Имя сохранено.');
        },
        error: (error: HttpErrorResponse) => {
          this.failed.set(true);
          this.message.set(error.status === 400 ? 'Укажите имя.' : 'Не удалось сохранить профиль.');
        },
      });
  }
}
