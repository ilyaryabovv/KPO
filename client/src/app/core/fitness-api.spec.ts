import { HttpErrorResponse } from '@angular/common/http';
import { bookingMessage, registerMessage } from './fitness-api';

describe('bookingMessage', () => {
  it('asks the guest to sign in', () => {
    expect(bookingMessage(new HttpErrorResponse({ status: 401 }))).toBe(
      'Сначала войдите в систему.',
    );
  });

  it('explains a duplicate and a full class', () => {
    expect(bookingMessage(error(409, 'Duplicate'))).toBe('Вы уже записаны на это занятие.');
    expect(bookingMessage(error(400, 'NoFreeSeats'))).toBe('Свободных мест не осталось.');
  });

  it('explains a missing class', () => {
    expect(bookingMessage(new HttpErrorResponse({ status: 404 }))).toBe('Занятие не найдено.');
  });
});

describe('registerMessage', () => {
  it('explains a duplicate email, a short password and an empty name', () => {
    expect(registerMessage(error(409, 'DuplicateEmail'))).toBe('Эта почта уже зарегистрирована.');
    expect(registerMessage(error(400, 'WeakPassword'))).toBe(
      'Пароль должен быть не короче 6 символов.',
    );
    expect(registerMessage(error(400, 'EmptyName'))).toBe('Укажите имя.');
  });
});

function error(status: number, code: string): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { error: code } });
}
