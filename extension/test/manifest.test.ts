import { createHash } from 'node:crypto';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { describe, expect, it } from 'vitest';
import { ICONS } from '../src/icons';

interface Manifest {
  key?: string;
  [name: string]: object | string | number | undefined;
}

const here = (path: string): string => fileURLToPath(new URL(path, import.meta.url));
const read = (path: string): string => readFileSync(here(path), 'utf8');

const manifest: Manifest = JSON.parse(read('../manifest.json'));
const publicKey = read('../manifest-key.txt').trim();

function field(name: string): object | string | number | undefined {
  return manifest[name];
}

/** Chrome derives the extension id from the first 16 bytes of the SHA-256 of the DER key, each nibble written as a to p. */
function extensionId(base64Key: string): string {
  const hash = createHash('sha256').update(Buffer.from(base64Key, 'base64')).digest('hex').slice(0, 32);

  return [...hash].map((digit) => String.fromCharCode(97 + Number.parseInt(digit, 16))).join('');
}

describe('manifest', () => {
  it('carries the public key from manifest-key.txt', () => {
    expect(field('key')).toBe(publicKey);
  });

  it('gives the extension the id the app registers for its native host', () => {
    expect(extensionId(publicKey)).toBe('pffggmajnklhkjjgldpojacknecfkmlc');
    expect(extensionId(manifest.key ?? '')).toBe('pffggmajnklhkjjgldpojacknecfkmlc');
  });

  it('asks for exactly the permissions the capture needs', () => {
    expect(field('permissions')).toEqual(['activeTab', 'scripting', 'nativeMessaging', 'debugger', 'clipboardWrite', 'contextMenus']);
  });

  // Without icons the browser draws a grey letter in the toolbar.
  it('shows the app icon in the toolbar and the extensions page', () => {
    const sizes = ['16', '32', '48', '128'];
    const icons = sizes.map((size) => [size, `icons/icon-${size}.png`]);

    expect(field('icons')).toEqual(Object.fromEntries(icons));
    expect(field('action')).toMatchObject({ default_icon: Object.fromEntries(icons) });

    for (const [size, path] of icons) {
      const png = readFileSync(here(`../${path}`));

      expect(png.readUInt32BE(16)).toBe(Number(size));
      expect(png.readUInt32BE(20)).toBe(Number(size));
    }
  });

  it('asks for no host access', () => {
    expect(field('host_permissions')).toBeUndefined();
    expect(field('optional_host_permissions')).toBeUndefined();
    expect(field('content_scripts')).toBeUndefined();
  });

  // A browser popup is a square, solid box; the panel is drawn on the page so it can look like the app.
  it('is a Manifest V3 extension named NoMercy Share whose button opens the panel on the page', () => {
    expect(field('manifest_version')).toBe(3);
    expect(field('name')).toBe('NoMercy Share');
    expect(field('action')).not.toHaveProperty('default_popup');
  });
});

describe('icons', () => {
  it('are the generated Moooom paths of the app', () => {
    const generated = readFileSync(here('../../src/NoMercy.Share.App/Icons/MoooomIconData.g.cs'), 'utf8');

    for (const path of Object.values(ICONS)) {
      expect(generated).toContain(`"${path}"`);
    }
  });
});
