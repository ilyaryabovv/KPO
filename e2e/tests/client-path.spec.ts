import { expect, test } from '@playwright/test';

test.describe.configure({ mode: 'serial' });

test('guest opens the schedule and a workout card', async ({ page }) => {
  await page.goto('/');
  const card = page.locator('ul.board').first().locator('.slot-board', { hasText: 'Утренняя йога' });
  await expect(card).toBeVisible();
  await card.getByRole('link', { name: 'Открыть' }).click();
  await expect(page.getByRole('heading', { name: 'Утренняя йога' })).toBeVisible();
  await expect(page.getByRole('button', { name: 'Войти и записаться' })).toBeVisible();
});

test('wrong password stays on the login page', async ({ page }) => {
  await page.goto('/login');
  await page.locator('#email').fill('anna@fitness.local');
  await page.locator('#password').fill('wrong-password');
  await page.getByRole('button', { name: 'Войти' }).click();
  await expect(page.getByRole('alert')).toHaveText('Неверная почта или пароль.');
});

test('client books and cancels morning yoga', async ({ page }) => {
  await page.goto('/login');
  await page.locator('#email').fill('anna@fitness.local');
  await page.locator('#password').fill('demo123');
  await page.getByRole('button', { name: 'Войти' }).click();
  await expect(page.getByText('Анна Котова')).toBeVisible();

  await page.goto('/slots/morning-yoga');
  const when = await page.locator('article .when').innerText();
  const dateTime = when.split(' · ').slice(0, 2).join(' · ');
  const booked = () => page.locator('.card', { hasText: dateTime });

  await page.goto('/bookings');
  if (await booked().count()) {
    await booked().getByRole('button', { name: 'Отменить запись' }).click();
    await expect(booked()).toHaveCount(0);
  }

  await page.goto('/slots/morning-yoga');
  await page.getByRole('button', { name: 'Записаться' }).click();
  await expect(page).toHaveURL(/\/bookings$/);
  await expect(booked().getByRole('heading', { name: 'Утренняя йога' })).toBeVisible();

  await booked().getByRole('button', { name: 'Отменить запись' }).click();
  await expect(page.getByText('Запись отменена, место снова свободно.')).toBeVisible();
  await expect(booked()).toHaveCount(0);
});

test('registration signs the new client in', async ({ page }) => {
  const email = `lab7-${Date.now()}@fitness.local`;
  await page.goto('/register');
  await page.locator('#name').fill('Тест Лаб7');
  await page.locator('#reg-email').fill(email);
  await page.locator('#reg-password').fill('secret1');
  await page.getByRole('button', { name: 'Создать учётную запись' }).click();
  await expect(page.getByText('Тест Лаб7')).toBeVisible();

  await page.goto('/bookings');
  await expect(page.getByText('Записей пока нет.')).toBeVisible();
});
