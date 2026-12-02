# Issues and follow-ups

The README was corrected in this run. These facts are stale in pages that were out of scope (docs/guide.md and the other docs pages are only linked from the README). They are listed for the owner to file or fix. No issue has been filed from this run.

## Stale in docs/guide.md (follow-up, not rewritten)

1. docs/guide.md:55 and :59-61 describe a **Copy image** button and a choice box with three buttons. The box has **Copy link** and **Done** only (src/NoMercy.Share.App/Bar/BarWindow.axaml:137-138); the picture is on the clipboard before the box opens (src/NoMercy.Share.Core/Bar/BarViewModel.cs, ShareAsync, around line 822).
2. docs/guide.md:65 captions docs/images/bar-capture-done.png as the notice "Link copied". The picture was regenerated in this run and now shows the real box: "Screenshot copied", **Copy link**, **Done**. The caption and the text above it no longer match the picture.
3. docs/guide.md does not mention a click outside the box closing it (src/NoMercy.Share.App/Bar/BarWindow.axaml.cs:78-89), the GPU entries in the Settings Encoder list, or the recording border that follows a window.

## Code observations (for the owner to file when wanted)

1. src/NoMercy.Share.Core/Strings.resx:101 holds two `<data>` entries on one line. It works; it is a formatting slip.
2. The Settings window has no control for Start with Windows; the setting exists only in the settings file (Bar.StartAtSignIn, src/NoMercy.Share.Core/Settings/ShareDefaults.cs:177). The README links the guide for turning it off. Whether to add a control is a product decision.
3. A GPU encode that fails during the final squeeze repeats on the CPU without telling the user (src/NoMercy.Share.Platform.Windows/FfmpegScreenRecorder.cs, SqueezeAsync).
4. A configured browser path that does not exist gives no fallback to Edge or Chrome, although the code comment says it does (src/NoMercy.Share.Platform.Windows/BrowserLocator.cs:3,8-11).
5. The Discord uploader never shrinks a screenshot that is over the limit; it refuses it (src/NoMercy.Share.Storage.Discord/DiscordShareUploader.cs:46-49). The README says so.

## Facts that differ from the run's brief

- Releases: the tags run to v0.2.7, one more than the v0.2.3 to v0.2.6 the brief named. The README names no version number.
