import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface ScheduleEntry {
  slotId: string;
  workoutId: string;
  directionId: string;
  direction: string;
  title: string;
  description: string;
  trainerId: string;
  trainer: string;
  hall: string;
  durationMinutes: number;
  level: string;
  audience: string;
  gear: string;
  imageUrl: string;
  date: string;
  time: string;
  capacity: number;
  freeSeats: number;
}

export interface ScheduleEntryLite {
  slotId: string;
  title: string;
  directionId: string;
  trainerId: string;
  trainer: string;
  date: string;
  time: string;
  freeSeats: number;
  capacity: number;
}

export interface OwnBooking {
  slotId: string;
  title: string;
  date: string;
  time: string;
  hall: string;
  trainer: string;
}

export interface UserProfile {
  id: string;
  name: string;
  email: string;
  role: string;
}

export interface AuthResponse {
  token: string;
  userId: string;
  name: string;
  email: string;
  role: string;
  trainerId: string;
}

export interface WorkoutRow {
  id: string;
  title: string;
  description: string;
  trainerId: string;
  trainer: string;
  directionId: string;
  hall: string;
  durationMinutes: number;
  level: string;
  audience: string;
  gear: string;
  imageUrl: string;
}

export interface DirectionCard {
  id: string;
  title: string;
  summary: string;
  imageUrl: string;
  defaultAudience: string;
  defaultGear: string;
  upcomingSlots: number;
}

export interface DirectionPage {
  id: string;
  title: string;
  summary: string;
  imageUrl: string;
  defaultAudience: string;
  defaultGear: string;
  workouts: WorkoutRow[];
  upcoming: ScheduleEntryLite[];
}

export interface TrainerCard {
  id: string;
  name: string;
  roleTitle: string;
  bio: string;
  imageUrl: string;
  upcomingSlots: number;
}

export interface TrainerPage {
  id: string;
  name: string;
  roleTitle: string;
  bio: string;
  imageUrl: string;
  upcoming: ScheduleEntryLite[];
}

export interface ClientRow {
  id: string;
  name: string;
  email: string;
}

export interface VisitRow {
  slotId: string;
  clientId: string;
  clientName: string;
  title: string;
  date: string;
  time: string;
  visited: boolean;
}

export interface VisitSlotCard {
  slotId: string;
  title: string;
  direction: string;
  trainer: string;
  date: string;
  time: string;
  booked: number;
  visited: number;
}

export interface StatRow {
  title: string;
  direction: string;
  visits: number;
  bookings: number;
}

export interface WorkoutInput {
  title: string;
  description: string;
  hall: string;
  durationMinutes: number;
  directionId: string;
  level?: string;
  audience?: string;
  gear?: string;
}

export interface SlotInput {
  workoutId: string;
  date: string;
  time: string;
  capacity: number;
}

export interface ScheduleFilter {
  directionId?: string;
  trainerId?: string;
  freeOnly?: boolean;
}

interface ErrorBody {
  error?: string;
}

@Injectable({ providedIn: 'root' })
export class FitnessApi {
  private readonly http = inject(HttpClient);

  schedule(filter: ScheduleFilter = {}) {
    let params = new HttpParams();
    if (filter.directionId) {
      params = params.set('directionId', filter.directionId);
    }
    if (filter.trainerId) {
      params = params.set('trainerId', filter.trainerId);
    }
    if (filter.freeOnly) {
      params = params.set('freeOnly', 'true');
    }
    return this.http.get<ScheduleEntry[]>('/api/schedule', { params });
  }

  slot(id: string) {
    return this.http.get<ScheduleEntry>(`/api/schedule/${id}`);
  }

  directions() {
    return this.http.get<DirectionCard[]>('/api/directions');
  }

  direction(id: string) {
    return this.http.get<DirectionPage>(`/api/directions/${id}`);
  }

  trainers() {
    return this.http.get<TrainerCard[]>('/api/trainers');
  }

  trainer(id: string) {
    return this.http.get<TrainerPage>(`/api/trainers/${id}`);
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

  updateProfile(name: string) {
    return this.http.put<UserProfile>('/api/profile', { name });
  }

  workouts() {
    return this.http.get<WorkoutRow[]>('/api/staff/workouts');
  }

  saveWorkout(input: WorkoutInput, id?: string) {
    return id
      ? this.http.put<WorkoutRow>(`/api/staff/workouts/${id}`, input)
      : this.http.post<WorkoutRow>('/api/staff/workouts', input);
  }

  deleteWorkout(id: string) {
    return this.http.delete(`/api/staff/workouts/${id}`);
  }

  saveSlot(input: SlotInput, id?: string) {
    return id
      ? this.http.put<ScheduleEntry>(`/api/staff/slots/${id}`, input)
      : this.http.post<ScheduleEntry>('/api/staff/slots', input);
  }

  deleteSlot(id: string) {
    return this.http.delete(`/api/staff/slots/${id}`);
  }

  clients() {
    return this.http.get<ClientRow[]>('/api/staff/clients');
  }

  visitBoard() {
    return this.http.get<VisitSlotCard[]>('/api/staff/visit-board');
  }

  visits(slotId: string) {
    return this.http.get<VisitRow[]>(`/api/staff/visits/${slotId}`);
  }

  markVisit(slotId: string, clientId: string) {
    return this.http.post('/api/staff/visits', { slotId, clientId });
  }

  statistics() {
    return this.http.get<StatRow[]>('/api/staff/statistics');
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
