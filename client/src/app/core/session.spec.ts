import { SessionStore, safeReturnUrl } from './session';

describe('safeReturnUrl', () => {
  it('keeps a path inside the application', () => {
    expect(safeReturnUrl('/slots/morning-yoga')).toBe('/slots/morning-yoga');
  });

  it('replaces an empty or external address with the schedule', () => {
    expect(safeReturnUrl(null)).toBe('/');
    expect(safeReturnUrl('https://example.test')).toBe('/');
    expect(safeReturnUrl('//example.test')).toBe('/');
  });
});

describe('SessionStore', () => {
  beforeEach(() => sessionStorage.clear());

  it('remembers the signed-in client and clears it on leave', () => {
    const store = new SessionStore();
    store.enter({ token: 'token-1', userId: 'client-anna', name: 'Анна Котова', role: 'client' });

    expect(store.token()).toBe('token-1');
    expect(store.clientName()).toBe('Анна Котова');
    expect(store.role()).toBe('client');
    expect(sessionStorage.getItem('fc-token')).toBe('token-1');

    store.leave();

    expect(store.token()).toBeNull();
    expect(store.clientName()).toBeNull();
    expect(sessionStorage.getItem('fc-token')).toBeNull();
  });
});
