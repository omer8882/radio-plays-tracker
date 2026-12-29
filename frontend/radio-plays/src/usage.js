import { API_BASE_URL } from './config';

/**
 * Anonymous usage counting. Each call adds one to a daily total on the server.
 * No cookie, no storage, no visitor id, and nothing the visitor typed is sent.
 * The privacy page (pages/PrivacyPage.jsx) promises this, so change both together.
 * The server only accepts the pairs listed in UsageController.cs.
 */
export const trackUsage = (event, label = '') => {
  // sendBeacon survives the page being left, which outbound clicks need. A
  // browser without it goes uncounted.
  navigator.sendBeacon?.(`${API_BASE_URL}/api/usage?${new URLSearchParams({ event, label })}`);
};

// Counts the kind of page, not which song or artist it was.
const PAGE_LABELS = [
  [/^\/$/, 'home'],
  [/^\/top-hits\/?$/, 'top_hits'],
  [/^\/station\/[^/]+\/?$/, 'station'],
  [/^\/song\/[^/]+\/?$/, 'song'],
  [/^\/artist\/[^/]+\/?$/, 'artist'],
  [/^\/contact\/?$/, 'contact'],
  [/^\/privacy\/?$/, 'privacy']
];

export const pageLabel = (pathname) =>
  PAGE_LABELS.find(([pattern]) => pattern.test(pathname))?.[1];
