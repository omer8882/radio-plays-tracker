import { cleanup, fireEvent, render, screen } from '@testing-library/react';
import { afterEach, beforeEach, expect, test, vi } from 'vitest';
import { MemoryRouter } from 'react-router';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { HelmetProvider } from 'react-helmet-async';
import App from './App';
import StreamingLinks from './components/StreamingLinks';
import { pageLabel } from './usage';

let sent;

beforeEach(() => {
  sent = [];
  window.scrollTo = vi.fn(); // jsdom does not implement it
  navigator.sendBeacon = vi.fn((url) => {
    const params = new URL(url, 'http://localhost').searchParams;
    sent.push(`${params.get('event')}:${params.get('label')}`);
    return true;
  });
});

afterEach(() => {
  cleanup();
  delete navigator.sendBeacon;
});

const renderApp = (path) => render(
  <HelmetProvider>
    <QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}>
      <MemoryRouter initialEntries={[path]}><App /></MemoryRouter>
    </QueryClientProvider>
  </HelmetProvider>
);

test('labels carry the kind of page and never the song or artist id', () => {
  expect(pageLabel('/song/abc123')).toBe('song');
  expect(pageLabel('/artist/xyz')).toBe('artist');
  expect(pageLabel('/artist')).toBeUndefined(); // legacy redirect, counted at its target
  expect(pageLabel('/nope')).toBeUndefined();
});

test('the footer leads to the privacy page and both views are counted once', () => {
  renderApp('/');
  fireEvent.click(screen.getByRole('link', { name: 'מדיניות פרטיות' }));
  expect(screen.getByRole('heading', { level: 1, name: 'מדיניות פרטיות' })).toBeTruthy();
  expect(sent).toEqual(['page_view:home', 'page_view:privacy']);
});

test('opening a shared song link counts the page and the song', () => {
  renderApp('/top-hits?song=abc');
  expect(sent.sort()).toEqual(['page_view:top_hits', 'song_open:']);
});

test('streaming clicks are counted by service only', () => {
  render(<StreamingLinks title="Song" artist="Artist" />);
  for (const name of ['Spotify', 'Apple Music', 'YouTube']) {
    fireEvent.click(screen.getByRole('link', { name }));
  }
  expect(sent).toEqual(['outbound:spotify', 'outbound:apple_music', 'outbound:youtube']);
});

test('nothing breaks in a browser without sendBeacon', () => {
  delete navigator.sendBeacon;
  expect(() => renderApp('/privacy')).not.toThrow();
});
