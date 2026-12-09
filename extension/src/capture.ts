import {
  elementClip,
  fitsOnScreen,
  fullPageClip,
  reachesBeyondViewport,
  type Clip,
  type LayoutViewport,
  type PageSize,
} from './clip';
import { DEBUGGER_BAR_SETTLE_MS, DEBUGGER_PROTOCOL } from './config';
import { dataUrlToBase64 } from './dataUrl';
import { cancelPick, pickElement, type PickedElement } from './picker';
import { STRINGS } from './strings';

interface LayoutMetrics {
  cssContentSize?: { width: number; height: number };
  cssLayoutViewport?: LayoutViewport;
}

interface ScreenshotResult {
  data?: string;
}

/** The visible part of the tab, as base64 PNG. */
export async function captureVisible(windowId: number): Promise<string> {
  const dataUrl = await chrome.tabs.captureVisibleTab(windowId, { format: 'png' });

  return dataUrlToBase64(dataUrl);
}

/** Attaches the debugger for one job and always lets go of it, so the browser's debugging bar goes away. */
async function withDebugger<T>(tabId: number, job: () => Promise<T>): Promise<T> {
  await chrome.debugger.attach({ tabId }, DEBUGGER_PROTOCOL);

  // The bar makes the page shorter; measuring before that leaves a wrong strip at the bottom.
  await new Promise((settled) => setTimeout(settled, DEBUGGER_BAR_SETTLE_MS));

  try {
    return await job();
  } finally {
    // The tab may be gone already; there is then nothing left to detach from.
    await chrome.debugger.detach({ tabId }).catch(() => undefined);
  }
}

async function layoutMetrics(tabId: number): Promise<LayoutMetrics | undefined> {
  return chrome.debugger.sendCommand<object, LayoutMetrics>({ tabId }, 'Page.getLayoutMetrics');
}

async function screenshot(tabId: number, clip: Clip): Promise<string> {
  const viewport = (await layoutMetrics(tabId))?.cssLayoutViewport;
  const params = {
    format: 'png',
    // Going beyond resizes the page, and a web app can reload its content on that resize.
    captureBeyondViewport: viewport === undefined || reachesBeyondViewport(clip, viewport),
    fromSurface: true,
    clip,
  };
  const result = await chrome.debugger.sendCommand<typeof params, ScreenshotResult>(
    { tabId },
    'Page.captureScreenshot',
    params,
  );

  if (!result?.data) {
    throw new Error(STRINGS.noScreenshot);
  }

  return result.data;
}

function measurePage() {
  const root = document.documentElement;

  return {
    scrollWidth: root.scrollWidth,
    scrollHeight: root.scrollHeight,
    clientWidth: root.clientWidth,
    clientHeight: root.clientHeight,
  } as const satisfies PageSize;
}

/** The whole page, as base64 PNG, cut at the height cap. */
export async function captureFullPage(tabId: number, windowId: number): Promise<string> {
  const [measured] = await chrome.scripting.executeScript({ target: { tabId }, func: measurePage });

  // The debugger's bar above the page resizes it, and a web app can reload on that.
  if (measured?.result !== undefined && fitsOnScreen(measured.result)) {
    return captureVisible(windowId);
  }

  return withDebugger(tabId, async () => {
    const metrics = await layoutMetrics(tabId);
    const clip = fullPageClip(metrics?.cssContentSize ?? { width: 0, height: 0 });

    if (clip === null) {
      throw new Error(STRINGS.emptyPage);
    }

    return screenshot(tabId, clip);
  });
}

/** One element the user picked, as base64 PNG. */
export function captureElement(tabId: number, picked: PickedElement): Promise<string> {
  const scroll = { x: picked.scrollX, y: picked.scrollY };
  const clip = elementClip(picked, scroll, picked.devicePixelRatio);

  if (clip === null) {
    return Promise.reject(new Error(STRINGS.emptyElement));
  }

  return withDebugger(tabId, () =>
    screenshot(tabId, clip));
}

/** Lets the user pick an element on the page; null when they cancel. */
export async function pickOnPage(tabId: number): Promise<PickedElement | null> {
  const target = { tabId };
  const [injection] = await chrome.scripting.executeScript({ target, func: pickElement });

  return injection?.result ?? null;
}

/** Closes the picker on the page, so its pick answers null. */
export async function cancelPickOnPage(tabId: number): Promise<void> {
  await chrome.scripting.executeScript({ target: { tabId }, func: cancelPick });
}
