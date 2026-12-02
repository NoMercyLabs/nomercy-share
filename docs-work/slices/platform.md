# Slice: platform
Files given: 42
Files opened: 42

Saved by the manager from the scanner's reply. The public-surface table (signatures of internal-facing types the README never mentions) is left out; every fact the README uses is in "README facts", "Literal defaults" and "Traps" below. The scanner did not call Grimoira (a plain read of 42 files).

## Note on freshness
Scanned at d00a1eb. Commit b136ab8 (master, now the base of this branch) then added WindowFramePump.PlaceChanged and a presenter that moves the recording border with a dragged window and hides it while the window is minimized (read by the manager in RecordingBorderPresenter.cs, FfmpegScreenRecorder.cs:86-100, WindowFramePump.cs:ReportPlace). Line numbers in FfmpegScreenRecorder.cs and WindowFramePump.cs below can be a few lines off.

## Files opened
- src/NoMercy.Share.Platform.Windows/BrowserLocator.cs
- src/NoMercy.Share.Platform.Windows/BrowserProcess.cs
- src/NoMercy.Share.Platform.Windows/CdpConnection.cs
- src/NoMercy.Share.Platform.Windows/CdpWebPageCapture.cs
- src/NoMercy.Share.Platform.Windows/FfmpegEncoderProbe.cs
- src/NoMercy.Share.Platform.Windows/FfmpegProcess.cs
- src/NoMercy.Share.Platform.Windows/FfmpegScreenRecorder.cs
- src/NoMercy.Share.Platform.Windows/GdiScreen.cs
- src/NoMercy.Share.Platform.Windows/HookChordMatcher.cs
- src/NoMercy.Share.Platform.Windows/KeyboardHook.cs
- src/NoMercy.Share.Platform.Windows/MonitorList.cs
- src/NoMercy.Share.Platform.Windows/NativeHostRegistration.cs
- src/NoMercy.Share.Platform.Windows/NativeMethods.Hotkeys.cs
- src/NoMercy.Share.Platform.Windows/NativeMethods.cs
- src/NoMercy.Share.Platform.Windows/NoMercy.Share.Platform.Windows.csproj
- src/NoMercy.Share.Platform.Windows/RecordingSound.cs
- src/NoMercy.Share.Platform.Windows/ShellUrlOpener.cs
- src/NoMercy.Share.Platform.Windows/SignInStart.cs
- src/NoMercy.Share.Platform.Windows/SingleInstance.cs
- src/NoMercy.Share.Platform.Windows/WasapiWavRecorder.cs
- src/NoMercy.Share.Platform.Windows/Win32GlobalHotkeys.cs
- src/NoMercy.Share.Platform.Windows/WindowFinder.cs
- src/NoMercy.Share.Platform.Windows/WindowFramePump.cs
- src/NoMercy.Share.Platform.Windows/WindowsCaptureExclusion.cs
- src/NoMercy.Share.Platform.Windows/WindowsCredentialStore.cs
- src/NoMercy.Share.Platform.Windows/WindowsFolderAccess.cs
- src/NoMercy.Share.Platform.Windows/WindowsForegroundGrant.cs
- src/NoMercy.Share.Platform.Windows/WindowsInputPassThrough.cs
- src/NoMercy.Share.Platform.Windows/WindowsKeyCodes.cs
- src/NoMercy.Share.Platform.Windows/WindowsPlatformExtensions.cs
- src/NoMercy.Share.Platform.Windows/WindowsPointerMonitor.cs
- src/NoMercy.Share.Platform.Windows/WindowsScreenCapture.cs
- src/NoMercy.Share.Storage.Discord/DiscordLinkExpiry.cs
- src/NoMercy.Share.Storage.Discord/DiscordShareUploader.cs
- src/NoMercy.Share.Storage.Discord/DiscordStorageExtensions.cs
- src/NoMercy.Share.Storage.Discord/NoMercy.Share.Storage.Discord.csproj
- src/NoMercy.Share.Storage.S3/ContentTypes.cs
- src/NoMercy.Share.Storage.S3/NoMercy.Share.Storage.S3.csproj
- src/NoMercy.Share.Storage.S3/S3PutRequests.cs
- src/NoMercy.Share.Storage.S3/S3ShareUploader.cs
- src/NoMercy.Share.Storage.S3/S3StorageExtensions.cs
- src/NoMercy.Share.Storage.S3/ShareSidecar.cs

## Literal defaults
Core defaults live in src/NoMercy.Share.Core/Settings/ShareDefaults.cs (line numbers below). The saved settings file overrides them.

| Setting | Default (verbatim) | File:line |
| --- | --- | --- |
| Discord.MaxUploadMegabytes | 10 | ShareDefaults.cs:39 |
| Discord.TimeoutSeconds | 10 | ShareDefaults.cs:36 |
| Discord.CredentialName | "nomercy-share-discord" | ShareDefaults.cs:33 |
| Storage credential name | "nomercy-share" | ShareDefaults.cs:30 |
| Storage provider | "r2" (S3 uploader serves "r2" and "s3") | ShareDefaults.cs:7; S3ShareUploader.cs:22 |
| Region / ForcePathStyle | "auto" / true | ShareDefaults.cs:13,15 |
| Object key length | 10 | ShareDefaults.cs:18 |
| Expiry buckets | 1, 7, 30, 90 days; prefix exp-{0}d; keep | ShareDefaults.cs:21,23,25 |
| Expiry days | 30 | ShareDefaults.cs:42 |
| Recording.MaxSizeMegabytes | 50 | ShareDefaults.cs:70 |
| Recording.FrameRate | 30 | ShareDefaults.cs:77 |
| Recording codec / encoder / speed | "h264" / "cpu" / "fast" | ShareDefaults.cs:87,89,91 |
| Recording sound, microphone | false, false | ShareDefaults.cs:103,105 |
| Max compress attempts | 2 | ShareDefaults.cs:115 |
| Raw capture encode | libx264, preset ultrafast, crf 18 | FfmpegArguments.cs:8-9,58 |
| Encoder probe | 5 black frames 256x144 at 30 fps, 500k, limit 10 s | FfmpegArguments.cs:15,17,19; FfmpegEncoderProbe.cs:14 |
| Hotkeys | Bar Win+Shift+S, Region Ctrl+PrintScreen, FullScreen PrintScreen, Window Alt+PrintScreen, Record Shift+PrintScreen | ShareDefaults.cs:124-132 |
| Web capture | widths Desktop 1280, Phone 390, Tablet 834; height 800; scale 2; load timeout 30 s | ShareDefaults.cs:140-160 |
| Browser path | "" (empty means Edge, then Chrome) | ShareDefaults.cs:138 |
| StartAtSignIn | true; Run value "NoMercy Share", command "{exe}" --background | ShareDefaults.cs:177; SignInStart.cs:13,46 |
| FFmpeg download | latest release of NoMercy-Entertainment/nomercy-ffmpeg | ShareDefaults.cs:65; WindowsPlatformExtensions.cs:40 |

## Comment versus code
| Claim in the comment | What the code does | File:line |
| --- | --- | --- |
| BrowserLocator: "the one from the settings, else Edge, then Chrome" | A configured path that does not exist returns null; no fallback | BrowserLocator.cs:3,8-11 |
| FfmpegEncoderProbe: "Tests each GPU encoder family" | CPU is also in the family list; no ffmpeg gives CPU only without a test | FfmpegEncoderProbe.cs:8,35,38; VideoEncoder.cs:17 |
| FfmpegEncoderProbe: answers kept per codec for the life of the app | A CPU-only answer is removed from the cache at once | FfmpegEncoderProbe.cs:9,21-25 |
| FfmpegScreenRecorder.StartAsync: "a window or full screen is taken as it is now" | Full screen uses the monitor under the cursor | FfmpegScreenRecorder.cs:48,164-165 |
| WindowFramePump: pictures of a window, "whatever is in front of it or whether it is minimized" | A minimized window is not captured; the last good frame repeats | WindowFramePump.cs:8-10,115-118 |
| DiscordShareUploader: "Discord's link expiry is its own" | expiry argument unused; expiry read from the ex= query value | DiscordShareUploader.cs:36,37; DiscordLinkExpiry.cs:8-19 |

## Traps
| Behavior | Why it surprises | File:line |
| --- | --- | --- |
| Discord limit compares bytes as MB x 1024 x 1024 | 10 allows 10,485,760 bytes | DiscordShareUploader.cs:22,46 |
| Discord size check applies to every file kind | Above the limit the upload is refused ("The file is {0} MB; Discord takes up to {1} MB"); only videos are squeezed under min(recording cap, Discord limit); a screenshot is not shrunk in this slice | DiscordShareUploader.cs:46-49,55-58; ShareSettings.cs:70-74 |
| Discord file name is 10 random characters | never the capture's own name | DiscordShareUploader.cs:56-57 |
| S3 upload is two PUTs (object, then sidecar) | If the sidecar fails, the object is already public and the call throws | S3ShareUploader.cs:56-58 |
| S3 delete removes object and sidecar; CanDelete false for a link with a host id | a Discord link can never be deleted through S3 and the reverse | S3ShareUploader.cs:64,72-73,80 |
| Window recording size fixed at start | a grown window keeps the start size | WindowFramePump.cs:31-32,120 |
| Closed recorded window ends the file normally | not reported as a failure | WindowFramePump.cs:82-86 |
| Desktop Duplication probe fails over Remote Desktop | falls back to GDI with only a trace warning | FfmpegScreenRecorder.cs:114-124 |
| GPU encode failure | the squeeze repeats on the CPU silently | FfmpegScreenRecorder.cs:288-297 |
| Win chords | only chords containing Win use the low-level hook; the shell owns Win+Shift+S so it is served by the hook; a non-Win chord another program holds gets no fallback | HookChordMatcher.cs:56; Win32GlobalHotkeys.cs:82-90 |
| Missing sound device | recording goes on without that track and shows a notice | RecordingSound.cs:30-37,75-80 |
| Web capture | each capture starts its own headless browser with a fresh profile; pages are signed out | BrowserProcess.cs:10-12,105-123 |
| Instructions in content | none found in the 42 files | all files |

## README facts

Window recording (covered or minimized):
- A window is recorded from its own picture (PrintWindow), so a window that covers it does not show. FfmpegScreenRecorder.cs:78; WindowFramePump.cs:8-10,121,126.
- A minimized window gives no new picture; its last good frame repeats and the video keeps its length. WindowFramePump.cs:10,115-118.
- A window that is minimized at the start is not picked as the target. WindowFinder.cs:49.
- Closing the window ends the recording as a normal end. WindowFramePump.cs:82-86; FfmpegScreenRecorder.cs:193-196.
- The cursor is drawn on top by hand. WindowFramePump.cs:131-145.

Hotkeys:
- Defaults: show the bar Win+Shift+S; region Ctrl+PrintScreen; full screen PrintScreen; window Alt+PrintScreen; record Shift+PrintScreen. An empty value turns a hotkey off. ShareDefaults.cs:123-132.
- RegisterHotKey on a hidden window; Win chords the shell refuses are served by a low-level keyboard hook. Win32GlobalHotkeys.cs:82-84; HookChordMatcher.cs:10-11,56.

ffmpeg and encoders:
- Families: cpu, nvidia, intel, amd; codecs h264, hevc, av1, vp9; speeds fast, balanced, quality. Defaults h264, cpu, fast. VideoEncoder.cs:14,17,19; ShareDefaults.cs:87-91.
- Test encode: 5 black frames at 256x144; a family is offered only if ffmpeg exits 0 within 10 seconds. If ffmpeg is missing, only CPU is offered. FfmpegEncoderProbe.cs:14,33-36,39,43-54.
- Missing ffmpeg is downloaded from the latest NoMercy FFmpeg release. WindowsPlatformExtensions.cs:40.
- Recording is two steps: a raw file, then a squeeze to the size cap (default 50 MB, at most 2 attempts). On a GPU failure the squeeze repeats on the CPU. FfmpegScreenRecorder.cs:256-297; ShareDefaults.cs:70,115.
- System sound and microphone are off by default. ShareDefaults.cs:103,105.

Discord:
- Limit 10 MB by default. Above it the file is refused before any request. For video the recording cap drops to the smaller of the recording cap and the Discord limit, so videos are compressed. DiscordShareUploader.cs:46-49; ShareSettings.cs:70-74.
- Discord decides how long its links last (Strings.resx:40).

S3 and R2:
- Providers r2 and s3 share one code path; link is {PublicBaseUrl}/{key}; random 10-character key; expiry is a key prefix (exp-1d, exp-7d, exp-30d, exp-90d, keep) that needs one lifecycle rule per prefix on the host. S3ShareUploader.cs:22,36,61; ShareDefaults.cs:18-25; StorageSettings.cs:61.
- Credentials come from the Windows credential store (name nomercy-share). S3ShareUploader.cs:109-111.
