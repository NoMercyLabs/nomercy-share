/** The name the app registers its native messaging host under. */
export const HOST_NAME = 'tv.nomercy.share';

/** The tallest picture a capture may make, in CSS pixels. Taller pages are cut here so one tab cannot ask the browser for a gigantic image. */
export const MAX_FULL_PAGE_HEIGHT = 16384;

/** How long the page gets to settle after the browser shows its debugging bar above it, in milliseconds. */
export const DEBUGGER_BAR_SETTLE_MS = 500;

/** The version of the DevTools protocol the debugger attaches with. */
export const DEBUGGER_PROTOCOL = '1.3';
