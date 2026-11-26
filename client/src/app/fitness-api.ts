import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface ScheduleEntry {
  slotId: string;
  title: string;
  description: string;
  trainer: string;
  hall: string;
  durationMinutes: number;
  date: string;
  time: string;
  capacity: number;
  freeSeats: number;
}

export interface OwnBooking {
  slotId: string;
  title: string;
  date: string;
  time: string;
  hall: string;
  trainer: string;
}

export interface AuthResponse {
  token: string;
  userId: string;
  name: string;
  email: string;
  role: string;
}

interface ErrorBody {
  error?: string;
}

@Injectable({ providedIn: 'root' })
export class FitnessApi {
  private readonly http = inject(HttpClient);

  schedule() {
    return this.http.get<ScheduleEntry[]>('/api/schedule');
  }

  slot(id: string) {
    return this.http.get<ScheduleEntry>(`/api/schedule/${id}`);
  }

  book(slotId: string) {
    return this.http.post('/api/bookings', { slotId });
  }

  ownBookings() {
    return this.http.get<OwnBooking[]>('/api/bookings');
  }

  cancel(slotId: string) {
    return this.http.post(`/api/bookings/${slotId}/cancel`, {});
  }

  login(email: string, password: string) {
    return this.http.post<AuthResponse>('/api/auth/login', { email, password });
  }

  register(name: string, email: string, password: string) {
    return this.http.post<AuthResponse>('/api/auth/register', { name, email, password });
  }
}

export function bookingMessage(error: HttpErrorResponse): string {
  const code = (error.error as ErrorBody | null)?.error;
  if (error.status === 401) {
    return 'Сначала войдите в систему.';
  }
  if (code === 'Duplicate') {
    return 'Вы уже записаны на это занятие.';
  }
  if (code === 'NoFreeSeats') {
    return 'Свободных мест не осталось.';
  }
  if (error.status === 404) {
    return 'Занятие не найдено.';
  }
  return 'Не удалось записаться.';
}

export function registerMessage(error: HttpErrorResponse): string {
  const code = (error.error as ErrorBody | null)?.error;
  if (code === 'DuplicateEmail') {
    return 'Эта почта уже зарегистрирована.';
  }
  if (code === 'WeakPassword') {
    return 'Пароль должен быть не короче 6 символов.';
  }
  if (code === 'EmptyName') {
    return 'Укажите имя.';
  }
  if (code === 'Invalid') {
    return 'Укажите почту вида name@example.com.';
  }
  return 'Не удалось зарегистрироваться.';
}
