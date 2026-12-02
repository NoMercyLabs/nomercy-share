# Slice: core-1
Files given: 52
Files opened: 52

Saved by the manager from the scanner's reply. The public-surface table (signatures of internal types the README never mentions) is left out of this copy; every fact the README uses is in "README facts" and "Traps" below.

## Files opened
- src/NoMercy.Share.Core/Bar/BarAction.cs
- src/NoMercy.Share.Core/Bar/BarAsk.cs
- src/NoMercy.Share.Core/Bar/BarCommand.cs
- src/NoMercy.Share.Core/Bar/BarMode.cs
- src/NoMercy.Share.Core/Bar/BarPlacement.cs
- src/NoMercy.Share.Core/Bar/BarPositionStore.cs
- src/NoMercy.Share.Core/Bar/BarProgress.cs
- src/NoMercy.Share.Core/Bar/BarRow.cs
- src/NoMercy.Share.Core/Bar/BarViewModel.cs
- src/NoMercy.Share.Core/Bar/CaptureChoice.cs
- src/NoMercy.Share.Core/Bar/LastAction.cs
- src/NoMercy.Share.Core/Bar/LastActionStore.cs
- src/NoMercy.Share.Core/Capture/AreaPicker.cs
- src/NoMercy.Share.Core/Capture/AudioTrack.cs
- src/NoMercy.Share.Core/Capture/CaptureFiles.cs
- src/NoMercy.Share.Core/Capture/CaptureFlow.cs
- src/NoMercy.Share.Core/Capture/CaptureResult.cs
- src/NoMercy.Share.Core/Capture/EncodePass.cs
- src/NoMercy.Share.Core/Capture/FfmpegArguments.cs
- src/NoMercy.Share.Core/Capture/FfmpegDownload.cs
- src/NoMercy.Share.Core/Capture/FfmpegLocator.cs
- src/NoMercy.Share.Core/Capture/IEncoderProbe.cs
- src/NoMercy.Share.Core/Capture/IFfmpegInstall.cs
- src/NoMercy.Share.Core/Capture/IScreenCapture.cs
- src/NoMercy.Share.Core/Capture/IScreenRecorder.cs
- src/NoMercy.Share.Core/Capture/IWebPageCapture.cs
- src/NoMercy.Share.Core/Capture/PngEncoder.cs
- src/NoMercy.Share.Core/Capture/RecordingBorder.cs
- src/NoMercy.Share.Core/Capture/RecordingException.cs
- src/NoMercy.Share.Core/Capture/RecordingTarget.cs
- src/NoMercy.Share.Core/Capture/RegionMath.cs
- src/NoMercy.Share.Core/Capture/ScreenFrame.cs
- src/NoMercy.Share.Core/Capture/ScreenRect.cs
- src/NoMercy.Share.Core/Capture/SizeCapRetry.cs
- src/NoMercy.Share.Core/Capture/SqueezeOutcome.cs
- src/NoMercy.Share.Core/Capture/VideoBudget.cs
- src/NoMercy.Share.Core/Capture/VideoEncoder.cs
- src/NoMercy.Share.Core/Capture/VideoPlan.cs
- src/NoMercy.Share.Core/Capture/WebAddress.cs
- src/NoMercy.Share.Core/Capture/WebCaptureDevice.cs
- src/NoMercy.Share.Core/Capture/WebCaptureException.cs
- src/NoMercy.Share.Core/Capture/WebCaptureField.cs
- src/NoMercy.Share.Core/Capture/WebCaptureViewModel.cs
- src/NoMercy.Share.Core/Capture/WebClip.cs
- src/NoMercy.Share.Core/Capture/WebDeviceChoice.cs
- src/NoMercy.Share.Core/Discord/DiscordWebhookAddress.cs
- src/NoMercy.Share.Core/Hotkeys/HotkeyBinder.cs
- src/NoMercy.Share.Core/Hotkeys/HotkeyChord.cs
- src/NoMercy.Share.Core/Hotkeys/HotkeyKeys.cs
- src/NoMercy.Share.Core/Hotkeys/HotkeyModifiers.cs
- src/NoMercy.Share.Core/Hotkeys/HotkeyRegistration.cs
- src/NoMercy.Share.Core/Hotkeys/IGlobalHotkeys.cs

## Literal defaults
| Setting | Default | Read by | File:line |
|---|---|---|---|
| HotkeyBar | `"Win+Shift+S"` | HotkeyBinder.Start | src/NoMercy.Share.Core/Settings/ShareDefaults.cs:124 |
| HotkeyRegion | `"Ctrl+PrintScreen"` | HotkeySettings.Region | ShareDefaults.cs:126 |
| HotkeyFullScreen | `"PrintScreen"` | HotkeySettings.FullScreen | ShareDefaults.cs:128 |
| HotkeyWindow | `"Alt+PrintScreen"` | HotkeySettings.Window | ShareDefaults.cs:130 |
| HotkeyRecord | `"Shift+PrintScreen"` | HotkeySettings.Record | ShareDefaults.cs:132 |
| RecordingCodec | `"h264"` | VideoEncoder.From | ShareDefaults.cs:87 |
| RecordingEncoder | `"cpu"` | VideoEncoder.From | ShareDefaults.cs:89 |
| RecordingSpeed | `"fast"` | VideoEncoder.From | ShareDefaults.cs:91 |
| LastActionTask | Screenshot | LastAction | ShareDefaults.cs:186 |
| LastActionSource | Region | LastAction | ShareDefaults.cs:188 |
| Probe time limit | 10 seconds | FfmpegEncoderProbe.WorksAsync | src/NoMercy.Share.Platform.Windows/FfmpegEncoderProbe.cs:14 |
| ffmpeg search order | settings path, then `%LocalAppData%\NoMercy\binaries\ffmpeg\ffmpeg.exe`, then `%LocalAppData%\NoMercy Share\ffmpeg\ffmpeg.exe`, then PATH | FfmpegLocator.Find | Capture/FfmpegLocator.cs:11-35 |
| Captures folder | `Pictures\NoMercy Share` when blank; fallback `%LocalAppData%\NoMercy Share\Captures` (folder-name constants not opened; names come from doc comments) | CaptureFiles | Capture/CaptureFiles.cs:16-39 |

## Comment versus code
| Claim in the comment | What the code does | File:line |
|---|---|---|
| "waits for copy image or copy link under the bar" | The panel has only Copy link and Done; the picture is on the clipboard at once in ShareAsync (commit 5746c1c removed the button) | Bar/BarViewModel.cs:265, 823-827; src/NoMercy.Share.App/Bar/BarWindow.axaml:137-138 |
| VideoEncoder summary lists h264, hevc, av1 | Codecs also contains vp9 | Capture/VideoEncoder.cs:6, 14 |
| FfmpegDownload comment: checksum and manifest | The code requires GitHub's sha256 digest; the manifest is checked only when the release has one | Capture/FfmpegDownload.cs:9-10, 62-79 |
| RecordingOptions.IncludeAudio: record microphone or system audio | The bar never sets it; sound comes from RecordingSoundStore and the Microphone and Desktop audio switches | Bar/BarViewModel.cs:791; Capture/IScreenRecorder.cs:4 |

## Traps
| Behavior | Why it surprises | File:line |
|---|---|---|
| Capture-done wording for a picture is "Screenshot copied" (choice.picture); "Link copied" appears only after Copy link or a copied recent link | The screenshot tool labels the capture-done bar "Link copied" | Bar/CaptureChoice.cs:14; Strings.resx:110, 140; tools/NoMercy.Share.Screenshots/Program.cs:64 |
| Recording with a share host: after stop the panel says "Recording saved" with Copy link and Done; nothing goes on the clipboard; a click outside hides the bar but a video keeps its choice | Differs from a screenshot | BarWindow.axaml.cs:82-87; Bar/BarViewModel.cs:446 |
| No share host: a screenshot gets the bar message "Copied to clipboard. No share host is set up yet." with no panel | | Bar/BarViewModel.cs:832-833; Strings.resx:112 |
| Web page capture takes the screenshot path: picture on the clipboard at once, then "Screenshot copied" | | Bar/BarViewModel.cs:691-702, 820-827 |
| Web address field is pre-filled only from an https address on the clipboard; http typed by hand is accepted; the error says "Enter a full https:// address." | | Capture/WebCaptureViewModel.cs:43-46, 166; Capture/WebAddress.cs:20-21 |
| A hotkey pressed during an upload or a running capture does nothing and says nothing; Close bypasses the guard | | Bar/BarViewModel.cs:486-510 |
| The Settings hotkey list has 5 rows (bar, region, full screen, window, record); screenshot, web page, recent and settings have no hotkey | | Settings/SettingsViewModel.cs:22 |
| A GPU encoder is offered only after a real test encode exits 0 within 10 seconds; the CPU is always offered; a saved GPU choice that fails shows "{0} did not pass the test on this PC, so the CPU is used." | | Platform.Windows/FfmpegEncoderProbe.cs:14-41; Settings/SettingsViewModel.cs:143-147 |
| Escape with only an area pick waiting cancels the pick and keeps the bar; a second Escape hides it | | Bar/BarViewModel.cs:227-234 |
| The recording timer is mm:ss and minutes pass 59 | | Bar/BarViewModel.cs:815 |
| Download prompt says "(about 300 MB)", hard-coded in the string | | Strings.resx:148 |
| Searches that found nothing: no button bound to CopyImageCommand in BarWindow.axaml. No instruction-like text addressed to a reader in the 48 files. | | |

## README facts
| Behavior | Exact user-visible text | File:line |
|---|---|---|
| Screenshot with a share host set up: picture on the clipboard at once; panel under the bar | Text `Screenshot copied`; buttons `Copy link`, `Done`; Copy link shows `Uploading…`, then `Link copied` | Bar/BarViewModel.cs:820-827; Bar/CaptureChoice.cs:14; BarWindow.axaml:135-138; Strings.resx:110, 140, 143, 144, 146 |
| Screenshot with no share host | `Copied to clipboard. No share host is set up yet.` (bar message, no panel) | Bar/BarViewModel.cs:832-833; Strings.resx:112 |
| Recording stopped, share host set up: nothing on the clipboard | Panel `Recording saved`; buttons `Copy link`, `Done`; during the squeeze the record button reads `Processing video…` | Bar/BarViewModel.cs:748, 820-829; Strings.resx:26, 141 |
| Capture over the size limit | `The video is {0} MB, over the {1} MB limit.` | Bar/BarViewModel.cs:882-884; Strings.resx:120 |
| Web page capture | same panel as a screenshot; before capture: `Capture a web page`, `Address`, `CSS selector`, `Width`, `Capture`, `Pages open signed out.`; modes `Full page`, `Visible area`, `One element`; widths `Phone`, `Tablet`, `Desktop`, `1080p`, `1440p`, `4K` | Strings.resx:192-207 |
| Click outside the bar (focus moves to another program) | With no capture in progress the bar hides. A picture's panel is dismissed first; a video's panel is kept. During an area pick, a recording or an upload the bar does not hide. Focus moving to the app's own Settings window does not count. | src/NoMercy.Share.App/Bar/BarWindow.axaml.cs:56-65, 78-89; Bar/BarViewModel.cs:446 |
| Default hotkeys | bar `Win+Shift+S`; region `Ctrl+PrintScreen`; full screen `PrintScreen`; window `Alt+PrintScreen`; record `Shift+PrintScreen`. The bar hotkey shows the bar and repeats the last action; while recording it only shows the bar. | ShareDefaults.cs:124-132; Bar/BarViewModel.cs:656-672 |
| Hotkey conflict | `Hotkey {0} is in use by another app` | Hotkeys/HotkeyBinder.cs:23, 32; Strings.resx:127-129 |
| Bar tooltips | `Capture a region`, `Capture a window`, `Capture the full screen`, `Screenshot`, `Record the screen`, `Stop recording`, `Capture a web page`, `Recent links`, `Settings`, `Hide the bar`, `Drag to move the bar` | Strings.resx:9-13, 24-30 |
| Record row | targets `Area`, `Window`, `Full screen`; switches `Microphone`, `Desktop audio`; button `Start`; after Start `Recording started` | Strings.resx:14-23 |
| FFmpeg missing at Start | `Screen recording needs FFmpeg. Download NoMercy FFmpeg (about 300 MB)?` with `Download` and `Not now`; `Downloading FFmpeg… {0}%`; `FFmpeg is ready. Press record to start.` | Bar/BarViewModel.cs:781-788; Strings.resx:148-152 |
| Encoder list (Settings, Recording) | CPU always; `NVIDIA`, `Intel Quick Sync`, `AMD` only when they pass the test for the chosen codec. Default `cpu`. Codecs `H.264`, `HEVC (H.265)`, `AV1`, `VP9 smallest`; speeds `Fast`, `Balanced`, `Best quality`; defaults h264 and fast. | VideoEncoder.cs:17; SettingsViewModel.cs:143-147; Strings.resx:83-98 |
| How a GPU is tested | ffmpeg encodes 5 black frames (256x144) with the same options as a recording; a family counts only on exit code 0 within 10 seconds; the test runs when Settings opens and again when the codec changes | FfmpegEncoderProbe.cs:14, 38-54; FfmpegArguments.cs:121-128; SettingsViewModel.cs:346 |
| Folder access question | `Windows blocks NoMercy Share from saving in {0}. Allow the app?` with `Allow` and `Not now` | Bar/BarViewModel.cs:295; Strings.resx:130, 132 |

Open items the scanner did not read: HotkeySettings.Chords(), FfmpegScreenRecorder.cs apart from line 293, the ShareFlow.ShareAsync body. What reaches the clipboard for a video without a share host is not checked here. The next slices read them.
