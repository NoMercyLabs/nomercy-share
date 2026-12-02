# Surfaces

Everything a person can reach in NoMercy Share. The README is the only mapped page; a surface that the README only links to is claimed by the README as a one-line pointer, and a surface that belongs to the detail pages is excluded with that reason.

| Surface | Kind | Who | States | Page |
| --- | --- | --- | --- | --- |
| The bar (screenshot, record, web page, target group, recent, settings, cross) | screen | any user | idle, recording, processing, web panel open | /README |
| Screenshot of an area, window or full screen | task | any user | sharing not set up (clipboard only), sharing set up (box after capture) | /README |
| The box after a screenshot: Screenshot copied, Copy link, Done | screen | any user with sharing set up | open, closed by click outside, closed by Done | /README |
| The box after a recording: Recording saved, Copy link, Done | screen | any user with sharing set up | open, stays until Done | /README |
| Region picker | screen | any user | dimmed screen, selecting, cancelled with Esc | /README |
| Screen recording with sound options | task | any user | recording, processing, over the size limit, window covered or minimized | /README |
| Web page capture panel | screen | any user | full page, visible area, one element, bad address | /README |
| Recent links list | screen | any user | empty, filled, delete asked | /README |
| Settings window (General, Sharing, Hotkeys, Recording) | screen | any user | each section, save error | /README |
| Encoder list in Settings, Recording | setting | any user | CPU only, GPUs that passed a test encode | /README |
| Hotkeys, including Win+Shift+S | setting | any user | default, changed, turned off | /README |
| Copy link to Discord or S3-compatible storage | task | any user with sharing set up | uploaded, refused over 10 MB (Discord), failed | /README |
| Folder access question (Windows protection) | message | any user on first run | Allow, Not now, restart needed | excluded: detailed in docs/guide.md, outside this scope |
| FFmpeg download offer | message | any user who records | offered, downloading | /README |
| Update ready message with Restart and Not now | message | any user | ready, installed at next start | /README |
| Start with Windows | setting | any user | on by default, no control in Settings (settings file only) | /README |
| Quit NoMercy Share | command | any user | in Settings only | /README |
| Installer and uninstall | task | any user | unsigned warning, uninstall keeps captures | /README |
| Browser extension | task | any user | popup, element pick | excluded: its own page, docs/browser-extension.md |
| Storage setup and expiry | task | owner of the storage | R2, S3-compatible, expiry rules | excluded: its own page, docs/storage-hosts.md |
| Settings file | setting | advanced user | every key | excluded: its own page, docs/settings-file.md |
| Share page host | task | R2 owner | deployed | excluded: its own page, host/README.md |
| Build from source | command | contributor | build, test | excluded: its own page, docs/development.md |
