import { Routes } from '@angular/router';
import { BookingsPage } from './bookings';
import { LoginPage } from './login';
import { RegisterPage } from './register';
import { SchedulePage } from './schedule';
import { SlotPage } from './slot';

export const routes: Routes = [
  { path: '', component: SchedulePage },
  { path: 'slots/:id', component: SlotPage },
  { path: 'bookings', component: BookingsPage },
  { path: 'login', component: LoginPage },
  { path: 'register', component: RegisterPage },
];
