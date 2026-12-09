# User guide

How to use NoMercy Share, one task at a time. New here? Start with the [README](../README.md).

- [Open, hide and quit](#open-hide-and-quit)
- [The bar](#the-bar)
- [After a capture](#after-a-capture)
- [Take a screenshot](#take-a-screenshot)
- [Record the screen](#record-the-screen)
- [Capture a web page](#capture-a-web-page)
- [Capture from your browser](#capture-from-your-browser)
- [Hotkeys](#hotkeys)
- [Recent links](#recent-links)
- [Settings](#settings)
- [Set up sharing](#set-up-sharing)
- [The link you share](#the-link-you-share)
- [When Windows blocks saving](#when-windows-blocks-saving)

## Open, hide and quit

NoMercy Share starts hidden when you sign in to Windows, so its hotkeys always work. This begins after you have run it once.

- **Show the bar:** press `Win+Shift+S` (this also starts a capture), or start the app again.
- **Hide the bar:** click the cross, press Esc, or click in another program. The cross and Esc hide the bar even while it shows a message or a choice, or while a video is processed. It comes back when there is news. A running recording keeps the bar on screen. A click in another program hides the bar only when no capture is going on; see [The bar](#the-bar).
- **Quit the app:** open **Settings** and click **Quit NoMercy Share**.

To stop it starting with Windows, set `Bar.StartAtSignIn` to `false` in the [settings file](settings-file.md). The change takes effect the next time the app starts.

## The bar

The bar floats above your other windows. Drag it by the handle on the left, and it remembers where you left it. The icon buttons have tooltips. Tab and Enter work if you prefer the keyboard.

From left to right: the handle, **Screenshot**, **Record the screen**, **Capture a web page**, the buttons that belong to the one you picked, then **Recent links**, **Settings** and the cross, **Hide the bar**.

| You pick | The row adds | When something happens |
| --- | --- | --- |
| **Screenshot** | **Area**, **Window**, **Full screen** | At once, when you click one of the three. |
| **Record the screen** | The same three, **Microphone**, **Desktop audio**, **Start** | When you click **Start**. |
| **Capture a web page** | **Full page**, **Visible area**, **One element** | When you click **Capture** in the options under the bar. |

The bar opens in the mode you used last. In screenshot mode it also marks the last of the three you used.

A click in another program hides the bar. It stays while a capture is going on: the area picker, a recording, the web page options or an upload. The box after a screenshot closes with it. The box after a recording stays, and the bar with it.

Esc closes the recent links list if it is open. Otherwise it cancels the open area picker or web page options. A finished capture keeps its box until you click **Copy link** or **Done**. When nothing is waiting, Esc hides the bar.

The bar moves out of the way of screen edges when it grows.

The bar and its tooltips are left out of your screenshots and recordings, although you can see them. This needs Windows 10 version 2004 or later. To include the bar, turn on **Show bar in captures** in [Settings](#settings), under General. A window screenshot still holds only that window.

## After a capture

What happens depends on whether you have [set up sharing](#set-up-sharing).

**Without sharing,** there is no **Copy link** choice. A picture goes straight to your clipboard. For a video, the clipboard gets the location of the file on your PC. The bar says that no share host is set up yet.

**With sharing,** a box opens under the bar. Nothing has been uploaded yet.

- After a screenshot or a web page capture, the box reads **Screenshot copied**. The picture is on your clipboard already.
- After a recording, the box reads **Recording saved**. Nothing is on your clipboard yet.

Then pick one:

- **Copy link** uploads the file and puts the link on the clipboard.
- **Done** closes the box without a link.

A click outside the box also closes a screenshot's box. A recording's box stays until you pick.

After **Copy link**, the bar says "Uploading…" and then "Link copied". If an upload fails, the box stays open, the bar says why, and the file stays on your PC.

![The bar with the box under it after a screenshot: the text Screenshot copied and the buttons Copy link and Done.](images/bar-capture-done.png)

Captures are also saved on your PC, normally in a `NoMercy Share` folder inside your Pictures folder. You can change the folder in the [settings file](settings-file.md#capture). See also [When Windows blocks saving](#when-windows-blocks-saving).

Captures from the [browser extension](#capture-from-your-browser) work differently: there is no choice.

## Take a screenshot

### An area

Click **Screenshot**, then **Area**, or press `Ctrl+PrintScreen`. The screen freezes and dims. Drag over the part you want; the size shows beside your selection. Let go of the mouse button or press Enter to capture. Press Esc to cancel.

![The region overlay: the screen is dimmed, a bright rectangle is selected and its size, 580 by 340, sits under it.](images/region-capture.png)

A selection stays on one monitor, because each monitor keeps its own display scale.

### A window

Click **Screenshot**, then **Window**, or press `Alt+PrintScreen`. You get the window you were using before you clicked the bar. If there was none, you get the window under the cursor. A window that others partly cover normally still comes out whole.

### The full screen

Click **Screenshot**, then **Full screen**, or press `PrintScreen`. You get the monitor your cursor is on.

For a window or the full screen, the bar hides for a moment while the picture is taken. With **Show bar in captures** on, it hides only for a window.

## Record the screen

Recording needs FFmpeg. If NoMercy Share finds none when you click **Start**, it offers to download [NoMercy FFmpeg](https://github.com/NoMercy-Entertainment/nomercy-ffmpeg/releases/latest). An FFmpeg on your PATH works too.

1. Click **Record the screen**, or press `Shift+PrintScreen`.
2. Pick what to record:
   - **Area** (picked at first): after **Start**, drag over part of the screen. Esc cancels.
   - **Window**: one window. The video shows that window even when another window covers it. The video keeps the size the window had at the start. If you minimize the window, the video holds its last picture until you restore it. If you close the window, the video ends there; press stop as usual to finish it.
   - **Full screen**: the monitor your cursor is on.
3. Turn **Microphone** and **Desktop audio** on or off.
4. Click **Start**.
5. To stop, click the record button or press `Shift+PrintScreen` again.

While you record:

- A colored border shows what is being recorded. It is not in the video, and your clicks go straight through it. On Windows older than version 2004, only the sides outside the recorded rectangle show. For a window, the border moves with the window when you drag it, and it hides while the window is minimized.
- The bar shows a red dot and a timer.
- You can still take screenshots: click **Screenshot** to bring its buttons back.

![The bar while recording: the record button is highlighted with a red dot, the timer reads 01:23, and the targets, sound switches and Start are gone.](images/bar-recording.png)

After you stop, the record button says **Processing video…** with a moving bar until the video is ready. A bar that was hidden comes back to show it.

The video is compressed to fit your size limit, 50 MB unless you change it. A long recording is compressed harder, so keep clips short if quality matters. If the video is still over the limit, the app tells you.

**Sound** is off until you turn it on. **Desktop audio** is what your speakers play. **Microphone** is your voice. Your choice is saved, and the same two switches are in [Settings](#settings) as **Record system sound** and **Record microphone**. If a microphone or sound output is missing, the recording still starts and the bar tells you what it left out.

## Capture a web page

This takes a picture of a page from its address. It needs Microsoft Edge or Google Chrome; Windows ships with Edge.

1. Click **Capture a web page** (the globe).
2. Pick **Full page**, **Visible area** or **One element**.
3. Fill in the options under the bar:
   - **Address**: filled in for you when your clipboard holds an `https` address.
   - **CSS selector**: only for **One element**, for example `#header`.
   - **Width**: **Phone**, **Tablet**, **Desktop**, **1080p**, **1440p** or **4K**. The width decides how the page lays itself out. Point at a choice to see it in pixels. You can [change the widths](settings-file.md#web-page-capture).
4. Click **Capture**, or press Enter.

To cancel, press Esc, click the cross, or pick **Screenshot** or **Record the screen**. This also works while a page is loading. If a page cannot be captured, the options stay open and say why.

![The bar in web page mode with its options joined under it: the line "Pages open signed out.", the address https://example.test/articles/made-up, full page (picked), visible area and one element buttons in the bar's row, six Width choices on two lines with Desktop picked, and Capture.](images/web-page-capture.png)

The page opens in a hidden, private browser that is closed again afterwards. It has no cookies, so you see the page as a signed-out visitor. Only `http` and `https` addresses are opened.

## Capture from your browser

To capture a page as *you* see it, signed in, use the browser extension for Edge and Chrome. It captures the tab you are looking at and hands the picture to NoMercy Share. The extension is not on a browser store yet, so you load it from this repository: [Browser extension](browser-extension.md) has the steps.

With sharing set up, an extension capture is **uploaded at once**, without asking. Without sharing it is only saved on your PC.

![The NoMercy Share panel at the top right of a page, with Full page, Visible area and Pick element.](images/extension-popup.png)

Click the extension's button to open the panel at the top right of the page. Escape or a click outside closes it. After a capture a short note there says how it went.

- **Full page** captures the whole page, up to a height of 16,384 CSS pixels.
- **Visible area** captures what is on screen.
- **Pick element** lets you point at one part of the page. It is highlighted as you move the mouse. Click to capture it, or press Esc to cancel.

![A page with one card highlighted by a teal outline and tint while Pick element is active.](images/extension-pick-element.png)

During **Pick element**, and **Full page** on a page taller than the window, the browser shows a "started debugging" bar for a moment. That is the browser telling you an extension is controlling the tab. Browser pages, extension stores and local files cannot be captured.

## Hotkeys

| Keys | What they do |
| --- | --- |
| `Win+Shift+S` | Show the bar and start what you started last |
| `Ctrl+PrintScreen` | Screenshot of an area |
| `Alt+PrintScreen` | Screenshot of a window |
| `PrintScreen` | Screenshot of the full screen |
| `Shift+PrintScreen` | Open record mode, or stop a recording |

You can change or turn off each one in [Settings](#settings).

`Win+Shift+S` normally opens the Windows Snipping Tool. NoMercy Share takes it over. To give it back, turn that hotkey off in Settings.

What "start what you started last" means:

- It can be a screenshot or a recording of an area, a window or the full screen, or a web page capture. It is remembered after a restart.
- Before you have started anything, it is a screenshot of an area.
- A window or full screen recording does not start by itself. You press **Start**.
- While you record, it only shows the bar.

While the screenshot area picker is open, the bar stays above it. Click another button on the bar, or press another hotkey (not `Win+Shift+S`), and your new choice starts instead. Esc closes the picker and leaves the bar on screen.

## Recent links

Click **Recent links** to see what you shared lately, newest first. Each row shows when you shared it and when it expires. You can copy the link again, open it in your browser, or delete it. With a row selected, Enter copies its link and Esc closes the list.

![The recent links list with three rows, each with copy, open and delete buttons: an image that expires in 29 days, a video that expires in 4 days and an expired image shown dimmed.](images/recent-links.png)

Delete always asks first, in the row itself.

- If NoMercy Share can delete the upload from the host, the link leaves the list only after the host has deleted it. If that fails, the row says why and offers **Try again**.
- If it cannot, the question says so: the link leaves the list, but the upload stays online.
- The file on your PC is never deleted.
- A browser can show its cached copy for up to one hour, and Discord can keep its preview. See [Deleting a shared link](storage-hosts.md#deleting-a-shared-link).

## Settings

Click the gear. **Save** checks every field and applies your changes at once. **Cancel** changes nothing.

![The Settings window on its General page: the section list on the left, the switches, default expiry and size limits on the right, and Quit NoMercy Share at the bottom.](images/settings.png)

| Section | What you set |
| --- | --- |
| General | What you change most: **Show bar in captures**, the default expiry (never, or 1, 7, 30 or 90 days), the two sound switches, and the largest video resolution and video file size. |
| Sharing | Where uploads go. The endpoint and keys are hidden; the eye button shows them. |
| Hotkeys | Click a field and press the keys you want. The cross turns a hotkey off. |
| Recording | Frame rate, codec, encoder and speed. The encoder list always has **CPU**. It adds each **NVIDIA**, **Intel Quick Sync** or **AMD** encoder that passes a short test encode on this PC. |

Your secret access key is stored in the Windows Credential Manager, not in a file. After saving, its box stays empty and shows "Saved". Leave it empty to keep the stored key.

A few more options live only in the [settings file](settings-file.md).

## Set up sharing

Until you set up sharing, nothing is uploaded. Your captures stay on your PC. Pictures you take in the app go to your clipboard; extension captures are only saved.

Open **Settings**, then **Sharing**, and pick a provider.

**Cloudflare R2, or another S3-compatible host.** Fill in the endpoint, bucket, region, public link base URL, access key id and secret access key. The public link base URL is the address your links start with, for example `https://share.example.test`. Each link is that address plus a random name that is very hard to guess. Anyone who has a link can open it. [Storage hosts](storage-hosts.md) explains how to make links expire, which you set up once.

**Discord.** Paste a channel's webhook address. Your file is posted to that channel, and its Discord link goes on your clipboard. Discord decides how long its links work. Files are limited to 10 MB by default. A recording is compressed to fit; a larger screenshot is not sent.

## The link you share

The [share page host](../host/README.md) is optional and works with Cloudflare R2. With it, a link opens a simple page with the picture, video or audio, an **Open original** button, a **Download** button, and how long the link still works. Chat apps that preview links show the picture itself. Add `?raw=1` to a link to get the plain file. An expired link says that it has expired until your storage deletes the file; after that, the page says nothing is there.

![The page a share link opens: a captured web page shown large, "Expires in 7 days" at the top right, and Open original and Download buttons below.](images/share-page.png)

Without the share page host, a link goes to wherever your storage's public address points, normally the plain file.

## When Windows blocks saving

Windows can stop an app it does not know from saving in your Pictures folder. This feature is called Controlled folder access. NoMercy Share then asks under the bar whether to allow itself.

- **Allow**: Windows asks for administrator permission. Windows gives an app its new access only when the app starts again, so NoMercy Share then restarts itself. If a capture is still waiting for your choice, it asks you first. After the restart, captures are saved in your Pictures folder again.
- **Not now**: the question stays away until you restart the app.

Until you allow it, captures are saved in a `Captures` folder inside `NoMercy Share` in your local app data, so nothing is lost.

![The bar with a question under it: Windows blocks NoMercy Share from saving in a folder, Allow the app? with Allow and Not now.](images/bar-windows-protection.png)
