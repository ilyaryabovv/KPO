import { Injectable, signal } from '@angular/core';

const tokenKey = 'fc-token';
const idKey = 'fc-client-id';
const nameKey = 'fc-client-name';

export interface AuthSession {
  token: string;
  userId: string;
  name: string;
}

@Injectable({ providedIn: 'root' })
export class SessionStore {
  readonly token = signal<string | null>(sessionStorage.getItem(tokenKey));
  readonly clientId = signal<string | null>(sessionStorage.getItem(idKey));
  readonly clientName = signal<string | null>(sessionStorage.getItem(nameKey));

  constructor() {
    if (!this.token()) {
      this.leave();
    }
  }

  enter(session: AuthSession): void {
    sessionStorage.setItem(tokenKey, session.token);
    sessionStorage.setItem(idKey, session.userId);
    sessionStorage.setItem(nameKey, session.name);
    this.token.set(session.token);
    this.clientId.set(session.userId);
    this.clientName.set(session.name);
  }

  leave(): void {
    sessionStorage.removeItem(tokenKey);
    sessionStorage.removeItem(idKey);
    sessionStorage.removeItem(nameKey);
    this.token.set(null);
    this.clientId.set(null);
    this.clientName.set(null);
  }
}

export function safeReturnUrl(value: string | null): string {
  if (value && value.startsWith('/') && !value.startsWith('//')) {
    return value;
  }
  return '/';
}
