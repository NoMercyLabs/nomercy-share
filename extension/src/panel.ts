import type { ShareMode } from './modes';

/** One button of the panel: its mode, its name and its 24-unit icon path. */
export interface PanelChoice {
  mode: ShareMode;
  label: string;
  path: string;
}

/** What the panel draws: the brand row and the choices. */
export interface PanelContent {
  brand: string;
  markPaths: readonly string[];
  choices: readonly PanelChoice[];
}

/**
 * Runs inside the page (chrome.scripting serializes it), so it uses nothing from this module. It draws the app's panel
 * at the top right: the bar's surface, ring, corners and shadow, the Settings brand row and rail pills. It answers with
 * the clicked mode, or null on Escape or a click outside. The panel is gone, and the page painted without it, before it
 * answers, so no capture can hold it.
 */
export function showPanel(content: PanelContent): Promise<ShareMode | null> {
  const hostId = 'nomercy-share-panel';

  document.getElementById(hostId)?.remove();

  return new Promise((resolve) => {
    const host = document.createElement('div');

    host.id = hostId;
    host.style.cssText = 'all: initial; position: fixed; top: 12px; right: 12px; z-index: 2147483647;';
    const shadow = host.attachShadow({ mode: 'closed' });
    const style = document.createElement('style');

    // Values of the app: ShareLook.Dark.axaml, SettingsStyles.axaml (surface, brand row, rail).
    // Concentric: corner 31 = pill radius 18 + padding 12 + ring 1.
    style.textContent = `
      .panel { box-sizing: border-box; width: 240px; padding: 12px; display: flex; flex-direction: column; gap: 12px;
        background: #161616; border: 1px solid rgb(255 255 255 / 25%); border-radius: 31px;
        box-shadow: 0 4px 12px rgb(0 0 0 / 40%); color: #ededed; font: 14px/1.4 system-ui, 'Segoe UI', sans-serif; }
      .brand { display: flex; align-items: center; gap: 12px; padding: 0 12px; line-height: 36px; font-weight: 600; }
      .brand svg { width: 20px; height: 20px; fill: #7a7a7a; }
      .rail { display: flex; flex-direction: column; gap: 4px; }
      button { all: unset; box-sizing: border-box; display: flex; align-items: center; gap: 12px; width: 100%;
        min-height: 36px; padding: 0 12px; border: 2px solid transparent; border-radius: 9999px; color: #888888;
        cursor: pointer; }
      button:hover, button:focus-visible { background: rgb(255 255 255 / 12%); color: #ededed; }
      button:active { background: rgb(255 255 255 / 20%); }
      button:focus-visible { border-color: rgb(255 255 255 / 25%); }
      button svg { width: 20px; height: 20px; flex: none; fill: none; stroke: currentColor; stroke-width: 1.5;
        stroke-linecap: round; stroke-linejoin: round; }
    `;

    const svgNamespace = 'http://www.w3.org/2000/svg';

    const svg = (viewBox: string, paths: readonly string[]): SVGSVGElement => {
      const element = document.createElementNS(svgNamespace, 'svg');

      element.setAttribute('viewBox', viewBox);
      element.setAttribute('aria-hidden', 'true');

      paths.forEach((shape, index) => {
        const path = document.createElementNS(svgNamespace, 'path');

        path.setAttribute('d', shape);

        // The first shape of the mark is the faint one, as in the app.
        if (viewBox === '0 0 130 130' && index === 0) {
          path.setAttribute('opacity', '0.45');
        }

        element.append(path);
      });

      return element;
    };

    const panel = document.createElement('div');

    panel.className = 'panel';
    panel.setAttribute('role', 'dialog');
    panel.setAttribute('aria-label', content.brand);

    const brand = document.createElement('div');

    brand.className = 'brand';
    brand.append(svg('0 0 130 130', content.markPaths), document.createTextNode(content.brand));

    const rail = document.createElement('div');

    rail.className = 'rail';

    let done = false;

    const finish = (mode: ShareMode | null): void => {
      if (done) {
        return;
      }

      done = true;
      window.removeEventListener('keydown', onKey, true);
      window.removeEventListener('pointerdown', onOutside, true);
      host.remove();

      // Two frames: the page is painted without the panel before any capture starts.
      requestAnimationFrame(() => requestAnimationFrame(() => {
        resolve(mode);
      }));
    };

    function onKey(event: KeyboardEvent): void {
      if (event.key === 'Escape') {
        event.preventDefault();
        event.stopPropagation();
        finish(null);
      }
    }

    function onOutside(event: PointerEvent): void {
      if (!event.composedPath().includes(host)) {
        finish(null);
      }
    }

    for (const choice of content.choices) {
      const button = document.createElement('button');

      button.type = 'button';
      button.append(svg('0 0 24 24', [choice.path]), document.createTextNode(choice.label));

      button.addEventListener('click', () => {
        finish(choice.mode);
      });

      rail.append(button);
    }

    panel.append(brand, rail);
    shadow.append(style, panel);
    document.documentElement.append(host);
    window.addEventListener('keydown', onKey, true);
    window.addEventListener('pointerdown', onOutside, true);
    rail.querySelector('button')?.focus({ focusVisible: false });
  });
}

/**
 * Runs inside the page. Shows a short result in the same panel look, at the same spot, and removes it after the given
 * time or on a click.
 */
export function showNotice(text: string, tone: 'done' | 'error' | 'info', milliseconds: number): void {
  const hostId = 'nomercy-share-notice';

  document.getElementById(hostId)?.remove();
  const host = document.createElement('div');

  host.id = hostId;
  host.style.cssText = 'all: initial; position: fixed; top: 12px; right: 12px; z-index: 2147483647;';
  const shadow = host.attachShadow({ mode: 'closed' });
  const notice = document.createElement('div');

  notice.setAttribute('role', 'status');
  notice.textContent = text;

  const color = tone === 'error'
    ? '#ec5d5e'
    : '#ededed';

  notice.style.cssText = `box-sizing: border-box; max-width: 320px; padding: 12px 18px; background: #161616;
    border: 1px solid rgb(255 255 255 / 25%); border-radius: 9999px; box-shadow: 0 4px 12px rgb(0 0 0 / 40%);
    color: ${color}; font: 14px/1.4 system-ui, 'Segoe UI', sans-serif; overflow-wrap: anywhere; cursor: default;`;

  shadow.append(notice);
  document.documentElement.append(host);

  host.addEventListener('click', () => {
    host.remove();
  });

  setTimeout(() => {
    host.remove();
  }, milliseconds);
}
