import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FitnessApi, registerMessage } from '../../core/fitness-api';
import { SessionStore, safeReturnUrl } from '../../core/session';

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterLink],
  templateUrl: './register.html',
})
export class RegisterPage {
  private readonly api = inject(FitnessApi);
  private readonly session = inject(SessionStore);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly name = signal('');
  readonly email = signal('');
  readonly password = signal('');
  readonly message = signal('');
  readonly busy = signal(false);
  readonly returnUrl = safeReturnUrl(this.route.snapshot.queryParamMap.get('returnUrl'));

  submit(): void {
    this.busy.set(true);
    this.message.set('');
    this.api
      .register(this.name().trim(), this.email().trim(), this.password())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (auth) => {
          this.session.enter({
            token: auth.token,
            userId: auth.userId,
            name: auth.name,
            role: auth.role,
            trainerId: auth.trainerId,
          });
          void this.router.navigateByUrl(this.returnUrl);
        },
        error: (error: HttpErrorResponse) => {
          this.busy.set(false);
          this.message.set(registerMessage(error));
        },
      });
  }
}
