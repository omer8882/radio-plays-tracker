export const songPath = (id) => `/song/${encodeURIComponent(id)}`;
export const artistPath = (id) => `/artist/${encodeURIComponent(id)}`;
export const stationPath = (name) => `/station/${encodeURIComponent(name)}`;

/**
 * Click handler for a real link that does something nicer than navigate, such as
 * opening the song modal. The href stays real because search engines only follow
 * <a href>, and so that "open in new tab" works.
 */
export const onPlainClick = (action) => (event) => {
  if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) {
    event.stopPropagation(); // the browser opens it; a clickable row must not react too
    return;
  }
  event.preventDefault();
  event.stopPropagation();
  action();
};
