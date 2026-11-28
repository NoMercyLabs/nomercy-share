# NoMercy Share

**Show someone what is on your screen, in a few seconds.**

You want to send a friend that error message, a clip of a bug, or a whole web page. NoMercy Share puts a small bar on your Windows desktop for exactly that. Take the screenshot or record the clip, pick **Copy link**, and paste it into your chat.

![The NoMercy Share bar: screenshot, record and web page buttons, then area, window and full screen, then recent links, settings and close.](docs/images/bar.png)

Your links live in a place **you** choose: a Discord channel, or your own online file storage (Cloudflare R2 or any S3-compatible service). In the app, nothing is uploaded until you ask for a link. The optional browser extension works differently: it [uploads at once](#your-privacy).

## What you can do

- **Take a screenshot** of an area, a window or your full screen.
- **Record your screen**, with your microphone and the sound of your PC if you want them. The video is compressed to fit your size limit, and the app tells you if it is still too big.
- **Capture a whole web page**, even the part you would have to scroll to, at phone, tablet or desktop width.
- **Paste or share.** Copy the picture itself, or copy a link to it.
- **Stay in control.** Find or delete your recent links from the bar. With your own storage, you can also make links expire.
- **Replace the Snipping Tool.** `Win+Shift+S` opens the bar and starts what you did last.

## Get started

NoMercy Share is for **Windows** today. It is built so that Linux and macOS support can be added, but neither exists yet.

1. Download **[the installer](https://github.com/NoMercyLabs/nomercy-share/releases/latest/download/NoMercyShare-win-Setup.exe)** (64-bit Windows).
2. Run it. It installs for your Windows account only, adds a shortcut and opens the bar.

You do not need to install anything else. The app **updates itself**: it downloads a new version in the background and installs it the next time it starts. You can also restart from the question under the bar to get it at once.

The installer is not code-signed, so Windows may warn you that it does not know the publisher. To run it, choose **More info**, then **Run anyway**. To remove the app, use **Installed apps** in Windows Settings. Your captures and settings stay.

To build it yourself, see [Development](docs/development.md).

### Your first screenshot

1. With the app running, press `Win+Shift+S`. The screen freezes and dims.
2. Drag over what you want to show.
3. Let go, then paste it anywhere. The picture is already on your clipboard.

That works right away, with no account and no setup. Captures are normally also saved in a `NoMercy Share` folder in your Pictures. Once you set up links, the app asks after each capture: **Copy image** or **Copy link** for a screenshot, **Copy link** for a video.

![The region picker: the screen is dimmed around a selected rectangle, with its size shown under it.](docs/images/region-capture.png)

### Get links

To use **Copy link**, tell NoMercy Share where to upload. Open **Settings** (the gear), then **Sharing**, and pick one:

| Where | Good for | You need |
| --- | --- | --- |
| **Discord** | The quickest start | A channel's webhook address (Discord creates it in the channel's settings). Files are limited to 10 MB by default: recordings are compressed to fit, but a larger screenshot is not sent. |
| **Cloudflare R2** or **S3-compatible** | Links on your own storage, with expiry | A storage "bucket" that is reachable on a public web address, plus its endpoint, region and access keys. |

[Set up sharing](docs/guide.md#set-up-sharing) lists what to fill in.

### Good to know

- **It keeps running.** After you have run it once, NoMercy Share starts hidden with Windows, so its hotkeys always work. The cross only hides the bar. To quit, open **Settings** and click **Quit NoMercy Share**. You can [turn off the start with Windows](docs/guide.md#open-hide-and-quit).- **`Win+Shift+S` is taken over.** If you want the Snipping Tool back, turn that hotkey off in Settings.
- **Recording needs FFmpeg.** If you do not have it when you click **Start**, the app offers to download it for you.
- **Web page capture needs Edge or Chrome.** Windows ships with Edge. Pages open signed out; to capture what you see while signed in, use the [browser extension](docs/browser-extension.md).

## Your privacy

- What you capture in the app is uploaded only when you pick **Copy link**. The [browser extension](docs/browser-extension.md) is the exception: if sharing is set up, what you capture with it is uploaded at once.
- A link has a random name that is very hard to guess, but **anyone who has the link can open it**. Check your capture for private details before you send it.
- Your secret access key is kept in the Windows Credential Manager, not in a settings file.

## Learn more

| If you want to | Read |
| --- | --- |
| Learn every feature | [User guide](docs/guide.md) |
| Capture from your browser | [Browser extension](docs/browser-extension.md) |
| Set up your storage and expiry | [Storage hosts](docs/storage-hosts.md) |
| Change advanced options | [Settings file](docs/settings-file.md) |
| Show your links on a tidy web page (optional, R2 only) | [Share page host](host/README.md) |
| Build or change the app | [Development](docs/development.md) |

## License

[MIT](LICENSE), NoMercy Labs.
