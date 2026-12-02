# Slice: core-2
Files given: 64
Files opened: 64

## Files opened
- src/NoMercy.Share.Core/ICaptureExclusion.cs
- src/NoMercy.Share.Core/IClipboard.cs
- src/NoMercy.Share.Core/ICredentialStore.cs
- src/NoMercy.Share.Core/IFolderAccess.cs
- src/NoMercy.Share.Core/IForegroundGrant.cs
- src/NoMercy.Share.Core/IInputPassThrough.cs
- src/NoMercy.Share.Core/IPointerMonitor.cs
- src/NoMercy.Share.Core/IUrlOpener.cs
- src/NoMercy.Share.Core/NativeHost/NativeHostArguments.cs
- src/NoMercy.Share.Core/NativeHost/NativeHostRunner.cs
- src/NoMercy.Share.Core/NativeHost/NativeHostSettings.cs
- src/NoMercy.Share.Core/NativeHost/NativeMessageCodec.cs
- src/NoMercy.Share.Core/NativeHost/NativeMessageTooLargeException.cs
- src/NoMercy.Share.Core/NativeHost/NativeMessageTruncatedException.cs
- src/NoMercy.Share.Core/NativeHost/NativeShareReply.cs
- src/NoMercy.Share.Core/NativeHost/NativeShareRequest.cs
- src/NoMercy.Share.Core/NativeHost/NativeShareRequestHandler.cs
- src/NoMercy.Share.Core/NoMercy.Share.Core.csproj
- src/NoMercy.Share.Core/ObservableObject.cs
- src/NoMercy.Share.Core/Recent/RecentKind.cs
- src/NoMercy.Share.Core/Recent/RecentLink.cs
- src/NoMercy.Share.Core/Recent/RecentLinks.cs
- src/NoMercy.Share.Core/Recent/RecentList.cs
- src/NoMercy.Share.Core/Recent/RecentRow.cs
- src/NoMercy.Share.Core/Recent/RecentRowState.cs
- src/NoMercy.Share.Core/ServiceCollectionExtensions.cs
- src/NoMercy.Share.Core/Settings/AudioSettings.cs
- src/NoMercy.Share.Core/Settings/CaptureSettings.cs
- src/NoMercy.Share.Core/Settings/ClipboardSettings.cs
- src/NoMercy.Share.Core/Settings/DiscordSettings.cs
- src/NoMercy.Share.Core/Settings/ExpiryChoice.cs
- src/NoMercy.Share.Core/Settings/ExpirySettings.cs
- src/NoMercy.Share.Core/Settings/HotkeyRow.cs
- src/NoMercy.Share.Core/Settings/HotkeySettings.cs
- src/NoMercy.Share.Core/Settings/LiveSettings.cs
- src/NoMercy.Share.Core/Settings/OptionChoice.cs
- src/NoMercy.Share.Core/Settings/ProviderChoice.cs
- src/NoMercy.Share.Core/Settings/RecentSettings.cs
- src/NoMercy.Share.Core/Settings/RecordingSettings.cs
- src/NoMercy.Share.Core/Settings/RecordingSoundStore.cs
- src/NoMercy.Share.Core/Settings/ResolutionChoice.cs
- src/NoMercy.Share.Core/Settings/SettingsFile.cs
- src/NoMercy.Share.Core/Settings/SettingsSection.cs
- src/NoMercy.Share.Core/Settings/SettingsViewModel.cs
- src/NoMercy.Share.Core/Settings/ShareDefaults.cs
- src/NoMercy.Share.Core/Settings/ShareSettings.cs
- src/NoMercy.Share.Core/Settings/ShareUploaderSelector.cs
- src/NoMercy.Share.Core/Settings/StorageSettings.cs
- src/NoMercy.Share.Core/Settings/WebCaptureSettings.cs
- src/NoMercy.Share.Core/Sharing/ClipboardPlan.cs
- src/NoMercy.Share.Core/Sharing/Expiry.cs
- src/NoMercy.Share.Core/Sharing/IShareUploader.cs
- src/NoMercy.Share.Core/Sharing/MegabyteText.cs
- src/NoMercy.Share.Core/Sharing/ShareDeletion.cs
- src/NoMercy.Share.Core/Sharing/ShareExceptions.cs
- src/NoMercy.Share.Core/Sharing/ShareFlow.cs
- src/NoMercy.Share.Core/Sharing/ShareKeyPlanner.cs
- src/NoMercy.Share.Core/Sharing/ShareLink.cs
- src/NoMercy.Share.Core/Sharing/ShareOutcome.cs
- src/NoMercy.Share.Core/Strings.cs
- src/NoMercy.Share.Core/Strings.resx
- src/NoMercy.Share.Core/Updates/IAppUpdater.cs
- src/NoMercy.Share.Core/Updates/UpdateFeed.cs
- src/NoMercy.Share.Core/Updates/UpdateFlow.cs

Beyond the slice (read only for a README fact, not counted above): src/NoMercy.Share.Storage.Discord/DiscordShareUploader.cs lines 38-56, src/NoMercy.Share.App/App.axaml.cs lines 100-130, src/NoMercy.Share.Core/Bar/BarViewModel.cs lines 380-412, src/NoMercy.Share.Platform.Windows/WindowsCredentialStore.cs lines 1-30, src/NoMercy.Share.Core/Capture/VideoEncoder.cs lines 14-24. Grimoira graph_query returned only nomercy-tv and player-kmp symbols, nothing for nomercy-share, so it gave no help here.

Paths in the tables below are relative to src/NoMercy.Share.Core/ unless a full src path is given. ShareDefaults.cs means Settings/ShareDefaults.cs.

## Public surface
Only what a person reaches through the UI or settings.json.

| Symbol | Signature (verbatim) | File:line |
|---|---|---|
| SettingsSection | `public enum SettingsSection { General, Sharing, Hotkeys, Recording }` (one member per line) | Settings/SettingsSection.cs:4 |
| settings.json top level | `Storage, Expiry, Clipboard, Discord, Bar, Updates, Capture, Recording, Hotkeys, Recent, WebCapture, NativeHost` | Settings/ShareSettings.cs:46-68 |
| StorageSettings | `Provider, Endpoint, Bucket, Region, ForcePathStyle, PublicBaseUrl, CredentialName, KeyLength, ExpiryBucketDays, ExpiryPrefixPattern, KeepPrefix, SidecarSuffix` | Settings/StorageSettings.cs:21-53 |
| DiscordSettings | `public string CredentialName`, `public int TimeoutSeconds`, `public double MaxUploadMegabytes` | Settings/DiscordSettings.cs:10-16 |
| ExpirySettings.DefaultDays | `public int? DefaultDays { get; init; } = ShareDefaults.ExpiryDays;` | Settings/ExpirySettings.cs:9 |
| ClipboardSettings.Content | `public ClipboardContent Content { get; init; } = ShareDefaults.ClipboardContent;` (Link, Image, Both) | Settings/ClipboardSettings.cs:21 |
| HotkeySettings | `public string Bar`, `Region`, `FullScreen`, `Window`, `Record` | Settings/HotkeySettings.cs:9-17 |
| BarSettings.StartAtSignIn | `public bool StartAtSignIn { get; init; } = ShareDefaults.StartAtSignIn;` | Settings/ShareSettings.cs:25 |
| BarSettings.ShowInCaptures | `public bool ShowInCaptures { get; init; } = ShareDefaults.ShowBarInCaptures;` | Settings/ShareSettings.cs:28 |
| UpdateSettings | `public bool Enabled`, `public int CheckHours`, `public string Source` | Settings/ShareSettings.cs:34-40 |
| RecentSettings | `public int MaxEntries`, `public int KeepExpiredDays` | Settings/RecentSettings.cs:7-10 |
| NativeHostSettings | `public int MaxMessageMegabytes`, `public IReadOnlyList<string> AllowedOrigins`, `public bool Register` | NativeHost/NativeHostSettings.cs:9-15 |
| RecordingSettings | `FfmpegPath, MaxSizeMegabytes, SizeHeadroom, TargetBitsPerPixel, FrameRate, MaxWidth, MaxHeight, Codec, Encoder, Speed, LowBudgetMinHeight, LowBudgetFrameRate, AudioBitrateKbps, Audio, FirstFrameWaitMilliseconds, StopTimeoutSeconds, CompressTimeoutSeconds, MaxCompressAttempts, StartupCheckMilliseconds` | Settings/RecordingSettings.cs:7-59 |
| CaptureSettings | `Folder, FileNamePattern, HideDelayMilliseconds, FullScreenArea` (CursorMonitor or VirtualScreen) | Settings/CaptureSettings.cs:20-28 |
| WebCaptureSettings | `BrowserPath, DesktopWidth, PhoneWidth, TabletWidth, FullHdWidth, QuadHdWidth, UltraHdWidth, Height, ScaleFactor, LoadTimeoutSeconds, SettleMilliseconds, MaxFullPageHeight` | Settings/WebCaptureSettings.cs:9-42 |
| Settings window Save, Cancel, Quit | `public void Save()`, `public void Cancel()`, `public ICommand QuitCommand => new BarCommand(_ =>` | Settings/SettingsViewModel.cs:467, 538, 545 |
| Settings window hotkey rows | `Hotkeys = [.. HotkeyActions.Select(action => new HotkeyRow(action, current.Hotkeys.Chords().GetValueOrDefault(action, string.Empty)))];` | Settings/SettingsViewModel.cs:86 |
| Hotkey row Clear | `public void Clear() => Chord = string.Empty;` | Settings/HotkeyRow.cs:43 |
| Recent row delete | `public void AskToDelete(RecentRow row)`, `public async Task DeleteAsync(RecentRow row)` (copy and open are in another slice) | Recent/RecentList.cs:38, 65 |
| Environment variable | `public const string DataFolderVariable = "NOMERCY_SHARE_DATA";` | Settings/SettingsFile.cs:11 |

## Literal defaults
| Setting | Default (verbatim) | Read by | File:line |
|---|---|---|---|
| Storage.Provider | `"r2"` | ShareUploaderSelector.Select | Settings/ShareDefaults.cs:7; Settings/ShareUploaderSelector.cs:14 |
| Storage.Region | `"auto"` | StorageSettings.Validate | ShareDefaults.cs:13 |
| Storage.ForcePathStyle | `true` | not read in this slice (S3 uploader, other slice) | ShareDefaults.cs:15 |
| Storage.KeyLength | `10` (allowed 8 to 64) | ShareKeyPlanner.NewId; StorageSettings.Validate | ShareDefaults.cs:18; Settings/StorageSettings.cs:12-14, 76 |
| Storage.ExpiryBucketDays | `[1, 7, 30, 90]` | ShareKeyPlanner.BucketDays; SettingsViewModel.ChoicesFor | ShareDefaults.cs:21; Sharing/ShareKeyPlanner.cs:44-57; Settings/SettingsViewModel.cs:644 |
| Storage.ExpiryPrefixPattern | `"exp-{0}d"` | ShareKeyPlanner.Plan | ShareDefaults.cs:23; Sharing/ShareKeyPlanner.cs:31 |
| Storage.KeepPrefix | `"keep"` | ShareKeyPlanner.Plan | ShareDefaults.cs:25; Sharing/ShareKeyPlanner.cs:36 |
| Storage.SidecarSuffix | `".json"` | ShareKeyPlanner.Plan | ShareDefaults.cs:27; Sharing/ShareKeyPlanner.cs:41 |
| Credential name used by the window when none is set | `"nomercy-share"` | SettingsViewModel.CredentialNameFor | ShareDefaults.cs:30; Settings/SettingsViewModel.cs:609-610 |
| Discord.CredentialName | `"nomercy-share-discord"` | SettingsViewModel.DiscordNameFor | ShareDefaults.cs:33; Settings/SettingsViewModel.cs:612-613 |
| Discord.TimeoutSeconds | `10` | Discord uploader (other slice) | ShareDefaults.cs:36 |
| Discord.MaxUploadMegabytes | `10` | src/NoMercy.Share.Storage.Discord/DiscordShareUploader.cs:46; ShareSettings.EffectiveRecording | ShareDefaults.cs:39; Settings/ShareSettings.cs:71-74 |
| Expiry.DefaultDays | `30` (null means never) | ExpirySettings.Default; Settings window list | ShareDefaults.cs:42; Settings/ExpirySettings.cs:9, 12 |
| Clipboard.Content | `Settings.ClipboardContent.Link` | ClipboardPlan.For via ShareFlow.ShareAsync | ShareDefaults.cs:10; Sharing/ShareFlow.cs:59 |
| Bar.NoticeSeconds | `3` | bar (other slice) | ShareDefaults.cs:45 |
| Capture.Folder | none (null); blank means "NoMercy Share" under Pictures | CaptureFiles (other slice) | Settings/CaptureSettings.cs:19-20; ShareDefaults.cs:48 |
| Capture.FileNamePattern | `"nomercy-share-{0:yyyyMMdd'T'HHmmssfff}Z"` | CaptureFiles (other slice) | ShareDefaults.cs:54 |
| Capture.HideDelayMilliseconds | `150` | CaptureFlow | ShareDefaults.cs:57 |
| Capture.FullScreenArea | `Settings.FullScreenArea.CursorMonitor` | CaptureFlow | ShareDefaults.cs:60 |
| Bar.ShowInCaptures | `false` | src/NoMercy.Share.Core/Bar/BarViewModel.cs:157; Settings checkbox | ShareDefaults.cs:121 |
| Hotkeys.Bar | `"Win+Shift+S"` | HotkeySettings.Chords; SettingsFile.FreeTheBarChord | ShareDefaults.cs:124 |
| Hotkeys.Region | `"Ctrl+PrintScreen"` | same | ShareDefaults.cs:126 |
| Hotkeys.FullScreen | `"PrintScreen"` | same | ShareDefaults.cs:128 |
| Hotkeys.Window | `"Alt+PrintScreen"` | same | ShareDefaults.cs:130 |
| Hotkeys.Record | `"Shift+PrintScreen"` | same | ShareDefaults.cs:132 |
| Recent.MaxEntries | `50` | RecentLinks.Add | ShareDefaults.cs:134; Recent/RecentLinks.cs:43 |
| Recent.KeepExpiredDays | `7` | RecentLinks.Kept | ShareDefaults.cs:136; Recent/RecentLinks.cs:90 |
| Recording.MaxSizeMegabytes | `50` (capped to the Discord limit when Discord is the provider) | Settings Max size field; EffectiveRecording | ShareDefaults.cs:70; Settings/ShareSettings.cs:73 |
| Recording.FrameRate | `30` | Settings Frame rate field | ShareDefaults.cs:77 |
| Recording.MaxWidth, MaxHeight | `1920`, `1080` | Settings Max resolution list | ShareDefaults.cs:79, 81 |
| Recording size choices | `[(1280, 720), (1920, 1080), (2560, 1440), (3840, 2160), (0, 0)]` | Settings/SettingsViewModel.cs:97 | ShareDefaults.cs:84 |
| Recording.Codec, Encoder, Speed | `"h264"`, `"cpu"`, `"fast"` | Settings lists | ShareDefaults.cs:87, 89, 91 |
| Recording.Audio SystemSound, Microphone | `false`, `false` | Settings checkboxes; bar record menu | ShareDefaults.cs:103, 105 |
| Recording.SizeHeadroom | `0.95` | recorder (other slice) | ShareDefaults.cs:73 |
| Recording.MaxCompressAttempts | `2` | recorder (other slice) | ShareDefaults.cs:115 |
| Updates.Enabled | `true` | Updates/UpdateFlow.cs:18 | ShareDefaults.cs:179 |
| Updates.CheckHours | `6` | src/NoMercy.Share.App/App.axaml.cs:108 as `Math.Max(1, settings.CheckHours)` | ShareDefaults.cs:181 |
| Updates.Source | `"https://github.com/NoMercyLabs/nomercy-share"` | Updates/UpdateFeed.cs:9; updater (other slice) | ShareDefaults.cs:183 |
| Bar.StartAtSignIn | `true` | src/NoMercy.Share.App/App.axaml.cs:124 | ShareDefaults.cs:177 |
| NativeHost.MaxMessageMegabytes | `64` | NativeHost/NativeMessageCodec.cs:10 | ShareDefaults.cs:170 |
| NativeHost.AllowedOrigins | `[ShareDefaults.ExtensionOrigin]` = `chrome-extension://pffggmajnklhkjjgldpojacknecfkmlc/` | NativeHost/NativeShareRequestHandler.cs:25 | NativeHost/NativeHostSettings.cs:12; ShareDefaults.cs:163-165 |
| NativeHost.Register | `true` | not read in this slice | ShareDefaults.cs:172 |
| Background start argument | `"--background"` | sign-in start (other slice) | ShareDefaults.cs:191 |
| WebCapture | Desktop `1280`, Phone `390`, Tablet `834`, 1080p `1920`, 1440p `2560`, 4K `3840`; Height `800`; ScaleFactor `2`; LoadTimeoutSeconds `30`; SettleMilliseconds `500`; MaxFullPageHeight `16384` | WebCaptureSettings.WidthOf | ShareDefaults.cs:140-160 |
| Settings file path | ApplicationData folder, then `NoMercy Share`, then `settings.json`; recent.json beside it | SettingsFile.DefaultPath; RecentLinks.DefaultPath | Settings/SettingsFile.cs:20-21; Recent/RecentLinks.cs:26 |

## Comment versus code
| Claim in the comment | What the code does | File:line |
|---|---|---|
| RecordingSettings.Codec: `The video codec of the shared file: "h264", "hevc" or "av1".` | VideoEncoder.Codecs is `["h264", "hevc", "av1", "vp9"]` and Strings.resx has `VP9 smallest`; the comment omits vp9 | Settings/RecordingSettings.cs:25; Capture/VideoEncoder.cs:14; Strings.resx:87 |
| HotkeySettings.Chords: `in a fixed order` | Builds a Dictionary and drops empty values; a Dictionary promises no order. The Settings window uses its own `HotkeyActions` array for order | Settings/HotkeySettings.cs:19-27; Settings/SettingsViewModel.cs:22 |
| NativeShareRequestHandler: `It never touches the clipboard.` | True: ShareAsync saves, uploads, records; no clipboard call | NativeHost/NativeShareRequestHandler.cs:10, 65-80 |
| ShareFlow: `A failed upload leaves it as it was.` | True: UploadAsync runs before any clipboard call, so an exception leaves the clipboard unchanged | Sharing/ShareFlow.cs:7, 58-68 |
| DiscordSettings.MaxUploadMegabytes: `A bigger file fails before the upload.` | True: the uploader throws before the POST when `size > discord.MaxUploadMegabytes * BytesPerMegabyte` | Settings/DiscordSettings.cs:15; src/NoMercy.Share.Storage.Discord/DiscordShareUploader.cs:46-48 |
| ClipboardPlan.For: `A video never goes on the clipboard as a picture, so its plan is the link alone.` | True for every Content value: `isPicture` is false for a video, so `image` is false and `text` is true | Sharing/ClipboardPlan.cs:17-23 |
| BarSettings.StartAtSignIn: `Start hidden at sign-in ... starting the app again shows the bar.` | This slice holds only the flag; App.axaml.cs:124 applies it with `new SignInStart(exe).Apply(settings.StartAtSignIn)`. The hidden start and "shows the bar again" are not checked here | Settings/ShareSettings.cs:24-25; src/NoMercy.Share.App/App.axaml.cs:124 |

## Traps
| Behavior | Why it surprises | File:line |
|---|---|---|
| No "Win+Shift+S takeover" option exists. Search: grep -rniE with the words takeover, take over, Win+Shift and shell over src *.cs, *.axaml, *.resx found only the default hotkey `Win+Shift+S`, a Settings comment, and a keyboard hook that serves Win chords the shell refuses | A README naming such an option describes something the code does not offer. Win+Shift+S is only the default of "Show the bar" | Settings/ShareDefaults.cs:124; Settings/SettingsViewModel.cs:553-559; src/NoMercy.Share.Platform.Windows/Win32GlobalHotkeys.cs:84 |
| Start with Windows has no Settings control. SettingsViewModel has no StartAtSignIn property; the only General control is "Show bar in captures" | The only switch is `Bar.StartAtSignIn` in settings.json (default true) | Settings/ShareSettings.cs:25; Settings/SettingsViewModel.cs:318-322 |
| Clipboard.Content has no Settings control. Default is Link, so a shared picture puts only the link on the clipboard | Strings.resx still holds `choice.copyimage` = `Copy image`, `choice.picture` = `Screenshot copied`, `choice.video` = `Recording saved`, `choice.done`, `notice.picture.copied`; whether code uses them is not checked here | Settings/ClipboardSettings.cs:21; Settings/ShareDefaults.cs:10; Strings.resx:140-145 |
| ShareFlow.CopyImageAsync and CopyLinkAsync exist; ShareAsync calls neither | The automatic path is ShareAsync (upload, then ClipboardPlan.For) | Sharing/ShareFlow.cs:21, 25, 40-71 |
| No share host and a video: the clipboard gets the FILE PATH as text. No share host and a picture: the image itself | A video "copy" is a path string | Sharing/ShareFlow.cs:45-55; Sharing/ClipboardPlan.cs:13-15 |
| Discord size limit refuses the file before upload; nothing in this slice shrinks a too-large screenshot. Over 10 MB (default) the error is `The file is {0} MB; Discord takes up to {1} MB`; the notice text is `Upload failed: {0}. The file is kept.` Where the bar shows it: not checked | README must not claim a big screenshot is sent or shrunk. Videos are limited at record time: `Math.Min(Recording.MaxSizeMegabytes, Discord.MaxUploadMegabytes)` | src/NoMercy.Share.Storage.Discord/DiscordShareUploader.cs:46-48; Strings.resx:48, 126; Settings/ShareSettings.cs:71-74 |
| A bad recording Max size sends the window to the General section; a bad Frame rate sends it to Recording. Which page holds the Max size field is in the .axaml, not read here | If Max size sits on the Recording page, the user lands on the wrong page | Settings/SettingsViewModel.cs:582-597 |
| Discord expiry is Discord's: `Discord decides how long its links last.` and `Discord links stop working after a while; Discord decides when.` | The 30-day default does not apply to Discord links | Strings.resx:39-40; Settings/ShareSettings.cs:70 |
| R2 and S3 expiry is a folder bucket: the lifetime rounds UP to the smallest of 1, 7, 30, 90 days that covers it, above 90 uses 90; "Never" uses folder `keep`. The host needs one lifecycle rule per prefix; the app also writes a sidecar `.json` name | Without lifecycle rules on the bucket, nothing expires | Sharing/ShareKeyPlanner.cs:28-38, 44-57; Settings/ShareDefaults.cs:20-27 |
| Delete question says `Cached up to 1 hour.` as a fixed string | Hardcoded claim, not computed | Strings.resx:176 |
| Expired links stay in Recent for 7 days; a corrupt recent.json is copied to `recent.json.bak` and read as empty | "Links vanish when they expire" is not exact | Recent/RecentLinks.cs:28, 85, 90 |
| Old settings migration: if the bar chord equals the region chord, region is reset to `Ctrl+PrintScreen` | A saved region hotkey can change on load | Settings/SettingsFile.cs:41-47 |
| Source comments name a person: `Bamo's headroom idea ... he used 9.5 for a 10 MB limit`, `Bamo's audio steps`; and `familiar to people who know ShareX` | Personal name and another product in product comments; do not copy to the README | Settings/ShareDefaults.cs:72, 95, 123; Settings/RecordingSettings.cs:40 |
| Strings.Get always uses culture `en`, whatever the Windows language | UI text is English only today | Strings.cs:11 |
| A bar update question appears only when no other question is open and no recording or processing runs; otherwise it is skipped and Ready fires once per version | The user may never see it; the update still installs at the next start | src/NoMercy.Share.Core/Bar/BarViewModel.cs:397-406; Updates/UpdateFlow.cs:27-30 |
| Updates run only for an installed copy (`updater.IsInstalled`); a build from source never updates | README "updates itself" holds for installed copies only | Updates/UpdateFlow.cs:18; Updates/IAppUpdater.cs:6-7 |
| Toolchain note 7 (Copy image removed) was not contradicted in this slice, but `Copy image` still exists as a resx key | See clipboard trap above | Strings.resx:142 |

## README facts
Paths relative to src/NoMercy.Share.Core/ unless a full src path is given.

| Behavior | Exact user-visible text (verbatim, from code or Strings.resx) | File:line |
|---|---|---|
| Picture, share host set up, default setting | Link only goes on the clipboard (Content = Link). Notice text: `Link copied` | Sharing/ShareFlow.cs:58-68; Sharing/ClipboardPlan.cs:18-23; Settings/ShareDefaults.cs:10; Strings.resx:110 |
| Picture, share host set up, Clipboard.Content = Image or Both (settings.json only) | Image only, or picture and link. `The picture and the link: a paste into a text field gives the link, into an editor the picture.` | Sharing/ClipboardPlan.cs:20-23; Settings/ClipboardSettings.cs:15 |
| Video, share host set up | Link only, whatever Content says | Sharing/ClipboardPlan.cs:17-23 |
| Picture, no share host | Nothing is uploaded; the picture is copied as an image. Notice text: `Copied to clipboard. No share host is set up yet.` (where it shows is not in this slice) | Sharing/ShareFlow.cs:42-55; Sharing/ClipboardPlan.cs:13-15; Strings.resx:112 |
| Video, no share host | Nothing is uploaded; the FILE PATH is copied as text | Sharing/ShareFlow.cs:50-53; Sharing/ClipboardPlan.cs:13-15 |
| Share status line in Settings | `Links go to {0}` (host of the Public link base URL, or `Discord`); `Not set up: captures stay on this PC`; `Not complete yet: captures stay on this PC until every field is filled in` | Settings/SettingsViewModel.cs:392-411; Strings.resx:51-53 |
| Providers | `Cloudflare R2`, `S3-compatible`, `Discord` | Settings/ProviderChoice.cs:8-10; Strings.resx:71-73 |
| R2 and S3 fields | `Provider`, `Endpoint`, `Bucket`, `Region`, `Public link base URL`, `Access key id`, `Secret access key`, `Show or hide`, `Default expiry`; the secret box shows `Saved` when stored | Strings.resx:54-63 |
| Field errors | `Enter the endpoint address.`, `Enter the bucket name.`, `Enter the region.`, `Enter the public link base URL.`, `Enter a full https:// address.`, `Enter the access key id and the secret access key.`, `Enter the secret access key again for this key id.` | Strings.resx:74-78, 107-108 |
| Discord setup | One field: `Webhook address`. Errors: `Enter a Discord webhook address.`, `Enter a full Discord webhook address, like https://discord.com/api/webhooks/….`. Helper: `Discord links stop working after a while; Discord decides when.` | Settings/SettingsViewModel.cs:213-217, 616-640; Strings.resx:38-42 |
| Discord failures | `Discord refused it ({0})`, `Discord did not answer in time`, `Discord could not be reached`, `Discord sent no link`, `the Discord webhook address is not valid` | Strings.resx:43-47 |
| Discord file size limit | Default 10 MB (`The largest file a Discord webhook takes without a boosted server.`). A larger file is refused before upload and not sent: `The file is {0} MB; Discord takes up to {1} MB`. Changeable as `Discord.MaxUploadMegabytes` in settings.json | Settings/ShareDefaults.cs:38-39; src/NoMercy.Share.Storage.Discord/DiscordShareUploader.cs:46-48; Strings.resx:48 |
| Upload failure notice | `Upload failed: {0}. The file is kept.` | Strings.resx:126 |
| Link expiry | Default 30 days. Settings > Default expiry list: `Never`, `1 day`, `7 days`, `30 days`, `90 days` (plus a custom value from settings.json). Discord: `Discord decides how long its links last.` | Settings/ShareDefaults.cs:21, 42; Settings/SettingsViewModel.cs:642-651; Strings.resx:40, 63-66 |
| Expiry text in Recent | `just now`, `{0} min ago`, `{0} h ago`, `{0} d ago`; `expired`, `expires in {0} min`, `expires in {0} h`, `expires in 1 day`, `expires in {0} days`; one line like `5 min ago · expires in 29 days` | Recent/RecentRow.cs:27-61; Strings.resx:183-191 |
| Recent links: list | Bar tooltip `Recent links`; empty: `No links yet. Capture something to share it.`; newest first; at most 50; expired links stay 7 days; file recent.json beside settings.json | Recent/RecentLinks.cs:10-12, 43; Strings.resx:28, 171; Settings/ShareDefaults.cs:134-136 |
| Recent links: copy and open | Row actions `Copy link` and `Open in browser`; open works only for https: `only https addresses can be opened.` | Strings.resx:172-173, 170; IUrlOpener.cs:3 |
| Recent links: delete | Button `Delete`. Host can delete: `Delete from the host?` + `Cached up to 1 hour.` + confirm `Delete`. Host cannot: `Only remove from the list?` + `The upload stays online.` + confirm `Remove`. Also `Cancel`. Running: `Deleting...`. Failure: `Not deleted`, `Try again`, `Something went wrong. The link is kept.`. The link leaves the list only after the host deleted the upload | Recent/RecentList.cs:61-93; Recent/RecentRowState.cs:42-52; Strings.resx:137-139, 174-182 |
| Settings sections | In order: `General`, `Sharing`, `Hotkeys`, `Recording`. Title `NoMercy Share settings`; list label `Settings sections`; buttons `Save`, `Cancel`, `Close settings`, `Quit NoMercy Share`; failed save `The settings were not saved: {0}` | Settings/SettingsSection.cs:4-10; Strings.resx:29-34, 101, 103-105, 147 |
| General controls | One checkbox `Show bar in captures`, helper `Screenshots and recordings. A window screenshot holds only that window.`, default off | Strings.resx:35-36; Settings/ShareDefaults.cs:121 |
| Recording controls | `Max size` (MB), `Frame rate` (fps), `Max resolution` (`720p`, `1080p`, `1440p`, `4K`, `Original size`), `Codec` (`H.264`, `HEVC (H.265)`, `AV1`, `VP9 smallest`), `Encoder` (`CPU`, `NVIDIA`, `Intel Quick Sync`, `AMD`; GPU ones only if a test encode passes), `Speed` (`Fast`, `Balanced`, `Best quality`), `Record system sound`, `Record microphone`. Note: `{0} did not pass the test on this PC, so the CPU is used.` | Strings.resx:79-102; Settings/SettingsViewModel.cs:119-148, 754-775; Settings/ResolutionChoice.cs:8-14 |
| Hotkey defaults | `Show the bar` = `Win+Shift+S`; `Capture a region` = `Ctrl+PrintScreen`; `Capture the full screen` = `PrintScreen`; `Capture a window` = `Alt+PrintScreen`; `Record the screen` = `Shift+PrintScreen`. An empty value turns a hotkey off | Settings/ShareDefaults.cs:123-132; Settings/HotkeyRow.cs:22-29; Strings.resx:10-12, 24, 67 |
| Hotkey Settings rows | One row per action in the order Show the bar, Region, Full screen, Window, Record. Click the field to record the next chord (`Press the new keys`; Win chords reach the field); a blank field shows `Off`; button `Turn off` clears it. Save checks each chord: `a hotkey needs a key, for example Ctrl+PrintScreen.`, `"{0}" is not a modifier. Use Ctrl, Alt, Shift or Win.`, `"{0}" is named twice.`, `"{0}" is not a key name.` | Settings/SettingsViewModel.cs:22, 553-572, 777-804; Strings.resx:68-70, 157-160 |
| Hotkey conflicts | `Hotkey {0} is in use by another app`, `Hotkeys {0} are in use by another app`, `Hotkey "{0}" cannot be used: {1}` | Strings.resx:127-129 |
| Secret access key | Windows Credential Manager, a generic credential named in settings.json (default `nomercy-share`); settings.json holds only the name. Discord webhook the same way, name `nomercy-share-discord`. Manual add with the cmdkey tool: /generic:NAME /user:ACCESS_KEY_ID /pass:SECRET | src/NoMercy.Share.Platform.Windows/WindowsCredentialStore.cs:7-9; Settings/StorageSettings.cs:5-8, 37-38; Settings/ShareDefaults.cs:29-33 |
| Updates | Installed copies only. Looks at each start and every 6 hours (minimum 1) at `https://github.com/NoMercyLabs/nomercy-share` (latest release files); downloads in the background; installs at the next start. Under the bar: `NoMercy Share {0} is ready. It installs at the next start.` with `Restart` and `Not now`; Restart quits and installs now. Skipped while recording, processing or another question is open. A failed look is only logged | Updates/UpdateFlow.cs:6-41; Updates/UpdateFeed.cs:8-12; src/NoMercy.Share.App/App.axaml.cs:103-109; src/NoMercy.Share.Core/Bar/BarViewModel.cs:397-409; Strings.resx:131, 134, 136 |
| Start with Windows | Default on (`Bar.StartAtSignIn` = true): starts hidden at sign-in so the hotkeys work; starting the app again shows the bar (comment). No Settings control | Settings/ShareSettings.cs:24-25; Settings/ShareDefaults.cs:177, 190-191; src/NoMercy.Share.App/App.axaml.cs:117-130 |
| Cross and Quit | Cross tooltip `Hide the bar` (only hides the bar). Settings button `Quit NoMercy Share` drops unsaved changes and ends the app | Strings.resx:30, 147; Settings/SettingsViewModel.cs:544-549 |
| Win+Shift+S takeover option | No such option found (search under Traps). Win+Shift+S is the default Show the bar chord | Settings/ShareDefaults.cs:124 |
| NativeHost | Browser extension (id `pffggmajnklhkjjgldpojacknecfkmlc`, host name `tv.nomercy.share`) sends a PNG of a page (fullPage, visible, element). The app saves it, and when a share host is set up uploads it at once and lists the link in Recent; with no share host it replies with the local path. It never touches the clipboard. Biggest message 64 MB. Errors: `This extension is not allowed to use NoMercy Share. Add its origin to NativeHost.AllowedOrigins in settings.json.`, `The request is not a share request.`, `The capture mode must be fullPage, visible or element.`, `The picture is not valid base64.`, `The picture is not a PNG file.`, `Upload failed: {0}`, `The picture could not be saved: {0}`, `The extension sent no message.`, `The message from the extension ended too soon.`, `The message is bigger than {0} MB. Raise NativeHost.MaxMessageMegabytes in settings.json.` Registers its browser manifest at start when `NativeHost.Register` is true (code not in this slice) | NativeHost/NativeShareRequestHandler.cs:10-80; NativeHost/NativeHostRunner.cs:6-20; Settings/ShareDefaults.cs:162-172; Strings.resx:216-225 |
