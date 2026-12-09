import { ICONS, MARK_PATHS } from './icons';
import { isShareMode, SHARE_MODES, type ShareMode } from './modes';
import { showNotice, showPanel } from './panel';
import { share, type ShareResult } from './share';
import { STRINGS } from './strings';
import { refusalFor } from './urls';

const MENU_PREFIX = 'share-';

const MENU_TITLES = {
  fullPage: STRINGS.fullPage,
  visible: STRINGS.visible,
  element: STRINGS.element,
} as const satisfies Record<ShareMode, string>;

/** Shows a result on the toolbar button, where the page cannot show the note (the right-click menu, refused pages). */
async function announce(tabId: number, result: ShareResult): Promise<void> {
  const failed = result.kind === 'error';

  await chrome.action.setBadgeBackgroundColor({ tabId, color: failed
    ? '#EC5D5E'
    : '#3A3A3A' });

  await chrome.action.setBadgeText({ tabId, text: failed
    ? '!'
    : '✓' });

  await chrome.action.setTitle({ tabId, title: result.text });
}

const NOTICE_MS = 4000;

/** Shows the result in the page, in the panel's look; where the page refuses scripts, the toolbar button carries it. */
const TONES = {
  error: 'error',
  cancelled: 'info',
  link: 'done',
  local: 'done',
} as const satisfies Record<ShareResult['kind'], 'error' | 'info' | 'done'>;

async function report(tabId: number, result: ShareResult): Promise<void> {
  const tone = TONES[result.kind];

  try {
    await chrome.scripting.executeScript({
      target: { tabId },
      func: showNotice,
      args: [result.text, tone, NOTICE_MS],
    });
  } catch {
    await announce(tabId, result);
  }
}

// The toolbar button opens the app's panel on the page itself: a browser popup is a square, solid box.
chrome.action.onClicked.addListener((tab) => {
  const tabId = tab.id;

  if (tabId === undefined) {
    return;
  }

  void (async () => {
    const refusal = refusalFor(tab.url);

    if (refusal !== null) {
      await announce(tabId, { kind: 'error', text: refusal });

      return;
    }

    const choices = SHARE_MODES.map((mode) => ({
      mode,
      label: MENU_TITLES[mode],
      path: ICONS[mode],
    }));
    const content = {
      brand: STRINGS.group,
      markPaths: MARK_PATHS,
      choices,
    };
    const [injection] = await chrome.scripting.executeScript({
      target: { tabId },
      func: showPanel,
      args: [content],
    });
    const mode = injection?.result;

    if (!isShareMode(mode)) {
      return;
    }

    await report(tabId, await share(mode, tabId));
  })().catch((error: Error) => announce(tabId, {
    kind: 'error',
    text: error instanceof Error
      ? error.message
      : String(error),
  }));
});

chrome.runtime.onInstalled.addListener(() => {
  chrome.contextMenus.removeAll(() => {
    for (const mode of SHARE_MODES) {
      chrome.contextMenus.create({
        id: `${MENU_PREFIX}${mode}`,
        title: MENU_TITLES[mode],
        contexts: ['action'],
      });
    }
  });
});

chrome.contextMenus.onClicked.addListener((info, tab) => {
  const mode = String(info.menuItemId).slice(MENU_PREFIX.length);

  if (tab?.id === undefined || !isShareMode(mode)) {
    return;
  }

  const tabId = tab.id;

  void share(mode, tabId).then((result) => report(tabId, result));
});
