import { Injectable, signal } from '@angular/core';

const tokenKey = 'fc-token';
const idKey = 'fc-client-id';
const nameKey = 'fc-client-name';
const roleKey = 'fc-role';
const trainerKey = 'fc-trainer-id';

export interface AuthSession {
  token: string;
  userId: string;
  name: string;
  role: string;
  trainerId?: string | null;
}

@Injectable({ providedIn: 'root' })
export class SessionStore {
  readonly token = signal<string | null>(sessionStorage.getItem(tokenKey));
  readonly clientId = signal<string | null>(sessionStorage.getItem(idKey));
  readonly clientName = signal<string | null>(sessionStorage.getItem(nameKey));
  readonly role = signal<string | null>(sessionStorage.getItem(roleKey));
  readonly trainerId = signal<string | null>(sessionStorage.getItem(trainerKey));

  constructor() {
    if (!this.token()) {
      this.leave();
    }
  }

  enter(session: AuthSession): void {
    sessionStorage.setItem(tokenKey, session.token);
    sessionStorage.setItem(idKey, session.userId);
    sessionStorage.setItem(nameKey, session.name);
    sessionStorage.setItem(roleKey, session.role);
    if (session.trainerId) {
      sessionStorage.setItem(trainerKey, session.trainerId);
    } else {
      sessionStorage.removeItem(trainerKey);
    }
    this.token.set(session.token);
    this.clientId.set(session.userId);
    this.clientName.set(session.name);
    this.role.set(session.role);
    this.trainerId.set(session.trainerId ?? null);
  }

  rename(name: string): void {
    sessionStorage.setItem(nameKey, name);
    this.clientName.set(name);
  }

  leave(): void {
    sessionStorage.removeItem(tokenKey);
    sessionStorage.removeItem(idKey);
    sessionStorage.removeItem(nameKey);
    sessionStorage.removeItem(roleKey);
    sessionStorage.removeItem(trainerKey);
    this.token.set(null);
    this.clientId.set(null);
    this.clientName.set(null);
    this.role.set(null);
    this.trainerId.set(null);
  }
}

export function safeReturnUrl(value: string | null): string {
  if (value && value.startsWith('/') && !value.startsWith('//')) {
    return value;
  }
  return '/';
}
