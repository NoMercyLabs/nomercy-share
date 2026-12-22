# NoMercy Share

**Show someone what is on your screen, in a few seconds.**

NoMercy Share puts a small bar on your Windows desktop for sending a screenshot or a clip of your screen, or a whole web page. Capture what you want. Pick **Copy link**. Paste the link into your chat.

![The NoMercy Share bar: screenshot, record and web page buttons, then area, window and full screen, then recent links, settings and close.](docs/images/bar.png)

Your links live in a place **you** choose: a Discord channel, or your own online file storage (Cloudflare R2 or any S3-compatible service). Nothing is uploaded until you ask for a link (the browser extension is [the exception](#your-privacy)).

## What you can do

- Take a screenshot of your full screen, or of any area or window you pick. It goes on your clipboard at once.
- Record your screen, with your microphone and the sound of your PC if you want them. Recording needs FFmpeg. If you do not have it, the app offers to download it when you start. The video is compressed to fit your size limit (Discord takes up to 10 MB by default), and the app tells you if it is still too big.
- Record one window. The video shows that window even when another window covers it, and the border moves with the window when you drag it.
- Record with your graphics card. **Settings**, then **Recording**, lists each NVIDIA, Intel or AMD encoder that works on your PC, next to the CPU.
- Capture a whole web page, even the part you would have to scroll to, at phone, tablet or desktop width. It needs Edge or Chrome and opens pages signed out. To capture what you see while signed in, use the [browser extension](docs/browser-extension.md).
- Share a link. Anyone who has a link can open it, so check your capture for private details first. Once you have [set up where to upload](#get-links), pick **Copy link** after a capture and paste the link.
- Stay in control. Find or delete your recent links from the bar. With your own storage, you can also make links expire.

## Get started

NoMercy Share is for **Windows** today.

The installer is not code-signed, so Windows may warn you that it does not know the publisher. If it does, choose **More info**, then **Run anyway**.

1. Download **[the installer](https://github.com/NoMercyLabs/nomercy-share/releases/latest/download/NoMercyShare-win-Setup.exe)** (64-bit Windows).
2. Run it.

The app **updates itself**: it checks for a new version when it starts and from time to time. A new version installs the next time the app starts. To get it at once, click **Restart** in the question under the bar.

To remove the app, use **Installed apps** in Windows Settings. Your captures and settings stay.

### Your first screenshot

`Win+Shift+S` normally opens the Windows Snipping Tool. While NoMercy Share runs, that key opens NoMercy Share instead. To give it back, see [Good to know](#good-to-know).

1. With the app running, press `Win+Shift+S`. The screen freezes and dims.
2. Drag over what you want to show.
3. Let go.
4. Paste it anywhere. The picture is already on your clipboard.

That works right away, with no account and no setup. Captures are normally also saved in a `NoMercy Share` folder in your Pictures.

![The area picker: the screen is dimmed around a selected rectangle, with its size, 580 × 340, shown under it.](docs/images/region-capture.png)

### Get links

To use **Copy link**, tell NoMercy Share where to upload. Open **Settings** (the gear), then **Sharing**, and pick one:

| Where | Good for | You need |
| --- | --- | --- |
| **Discord** | The quickest start | A webhook address for the channel. This is a private web address that lets an app post there. You make one in the channel's settings. Discord takes files up to 10 MB by default. Recordings are compressed to fit. A larger screenshot is not sent, so choose a smaller area or use your own storage. |
| **Cloudflare R2** or **S3-compatible** (any storage service that speaks the S3 protocol) | Links on your own storage, with expiry | A storage "bucket" (a top-level folder on the service) with a public web address, and its access keys. |

To fill in each field, follow [Set up sharing](docs/guide.md#set-up-sharing).

Once sharing is set up, a box opens under the bar after each screenshot. It reads **Screenshot copied**, because the picture is on your clipboard already. Click **Copy link** to upload it and copy its link. Click **Done**, or anywhere outside the box, to close it without a link.

![The bar with the box under it after a screenshot: the text Screenshot copied and the buttons Copy link and Done.](docs/images/bar-capture-done.png)

After a recording, the box reads **Recording saved**, with **Copy link** and **Done**. It stays open until you click one of them.

### Good to know

- **It keeps running.** After you have run it once, NoMercy Share starts hidden with Windows, so its hotkeys always work. The cross only hides the bar. To quit, open **Settings** and click **Quit NoMercy Share**. You can [turn off the start with Windows](docs/guide.md#open-hide-and-quit).
- **It takes over the Snipping Tool key.** `Win+Shift+S` normally opens the Windows Snipping Tool. To give it back, open **Settings**, then **Hotkeys**, and click **Turn off** next to that hotkey.

## Share a file from another program

Another program can ask NoMercy Share to turn a file into a link. It needs no window and works while NoMercy Share is running.

```
nomercy-share.exe --share "C:\path\to\file.png"
nomercy-share.exe --share "C:\path\to\file.mp4" --no-clipboard
```

It uploads with your current sharing settings and saved credential, adds the link to your recent links, and puts the link on the clipboard. Add `--no-clipboard` to leave the clipboard alone.

It prints one line of JSON and ends. The exit code is 0 when the link was made and 1 when it was not:

```
{"ok":true,"link":"https://example.com/abc","path":"C:\\path\\to\\file.png","error":null}
{"ok":false,"link":null,"path":"C:\\path\\to\\file.png","error":"The file does not exist."}
```

- Any file type uploads. Pictures and videos (png, jpg, gif, webp, mp4, webm) are sent with their type; other files are sent as plain files.
- A video is uploaded as it is. The size limit applies while NoMercy Share records, not to a file you hand over.
- The error says what went wrong in plain words, such as a missing file, no share host set up, or the message from the host when the upload fails. It never holds a password or key.

## Your privacy

- What you capture in the app is uploaded only when you pick **Copy link**. The [browser extension](docs/browser-extension.md) is the exception: if sharing is set up, what you capture with it is uploaded at once.
- A link has a random name that is very hard to guess, but **anyone who has the link can open it**. Check your capture for private details before you send it.

## Learn more

| If you want to | Read |
| --- | --- |
| Learn every feature | [User guide](docs/guide.md) |
| Capture from your browser | [Browser extension](docs/browser-extension.md) |
| Set up your storage and expiry | [Storage hosts](docs/storage-hosts.md) |
| Change advanced options | [Settings file](docs/settings-file.md) |
