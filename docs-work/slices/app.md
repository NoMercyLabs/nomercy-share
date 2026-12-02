# Slice: app
Files given: 45
Files opened: 45

Not opened (binary): src/NoMercy.Share.App/Assets/brand/icon-preview.png, src/NoMercy.Share.App/Assets/brand/installer-splash.png, src/NoMercy.Share.App/Assets/brand/nomercy-share.ico (sizes only).

Read in part on purpose: both NmTokens files (header and first entries), BarStyles.axaml, SettingsStyles.axaml, WebCaptureStyles.axaml (first lines), MoooomIconData.g.cs (first 1500 bytes), icons.json (first 600 bytes), nomercy-logo.svg (first 300 bytes). Settings/SettingsWindow.axaml scanned for every Loc, Text and Content line.

## Files opened
- src/NoMercy.Share.App/App.axaml
- src/NoMercy.Share.App/App.axaml.cs
- src/NoMercy.Share.App/Assets/nomercy-logo.svg
- src/NoMercy.Share.App/AvaloniaClipboard.cs
- src/NoMercy.Share.App/Bar/BarStyles.axaml
- src/NoMercy.Share.App/Bar/BarWindow.axaml
- src/NoMercy.Share.App/Bar/BarWindow.axaml.cs
- src/NoMercy.Share.App/Bar/BarWindowHost.cs
- src/NoMercy.Share.App/Bar/RecentPanel.axaml
- src/NoMercy.Share.App/Bar/RecentPanel.axaml.cs
- src/NoMercy.Share.App/Bar/ThumbnailConverter.cs
- src/NoMercy.Share.App/Icons/MoooomIcon.cs
- src/NoMercy.Share.App/Icons/MoooomIconData.g.cs
- src/NoMercy.Share.App/Icons/icons.json
- src/NoMercy.Share.App/LocExtension.cs
- src/NoMercy.Share.App/NativeHostMain.cs
- src/NoMercy.Share.App/NoMercy.Share.App.csproj
- src/NoMercy.Share.App/NoMercyMark.axaml
- src/NoMercy.Share.App/NoMercyMark.axaml.cs
- src/NoMercy.Share.App/PointerScreen.cs
- src/NoMercy.Share.App/Program.cs
- src/NoMercy.Share.App/Recording/RecordingBorderPresenter.cs
- src/NoMercy.Share.App/Recording/RecordingBorderWindow.axaml
- src/NoMercy.Share.App/Recording/RecordingBorderWindow.axaml.cs
- src/NoMercy.Share.App/Region/AvaloniaRegionSelector.cs
- src/NoMercy.Share.App/Region/EnvironmentRegionSelector.cs
- src/NoMercy.Share.App/Region/FrameBitmap.cs
- src/NoMercy.Share.App/Region/RegionOverlayWindow.axaml
- src/NoMercy.Share.App/Region/RegionOverlayWindow.axaml.cs
- src/NoMercy.Share.App/Settings/ChordCapsConverter.cs
- src/NoMercy.Share.App/Settings/ChordText.cs
- src/NoMercy.Share.App/Settings/SettingsStyles.axaml
- src/NoMercy.Share.App/Settings/SettingsWindow.axaml
- src/NoMercy.Share.App/Settings/SettingsWindow.axaml.cs
- src/NoMercy.Share.App/Theme/NmTheme.axaml
- src/NoMercy.Share.App/Theme/NmTokens.Dark.axaml
- src/NoMercy.Share.App/Theme/NmTokens.Light.axaml
- src/NoMercy.Share.App/Theme/ShareLook.Dark.axaml
- src/NoMercy.Share.App/Theme/ShareLook.Light.axaml
- src/NoMercy.Share.App/Uninstall.cs
- src/NoMercy.Share.App/VelopackUpdater.cs
- src/NoMercy.Share.App/WebCapture/WebCapturePanel.axaml
- src/NoMercy.Share.App/WebCapture/WebCapturePanel.axaml.cs
- src/NoMercy.Share.App/WebCapture/WebCaptureStyles.axaml
- src/NoMercy.Share.App/WebCapture/WebChoiceIcons.cs

## Note on freshness
Scanned before commit b136ab8 (2026-12-02), which made the recording border follow a dragged window and hide while it is minimized (RecordingBorderPresenter.cs). Re-read that file for the border facts.

## Traps
| Behavior | Why it surprises | File:line |
|---|---|---|
| The screenshot choice panel has "Copy link" and "Done" only; no Copy image button | README says "Copy image or Copy link". choice.copyimage is still in Strings.resx:142 but no XAML uses it | Bar/BarWindow.axaml:137-138 |
| "Click outside" is loss of focus; focus to another window of this app does not count | A capture in progress keeps the bar; a picture's choice is dismissed first; a video's choice stays | Bar/BarWindow.axaml.cs:58-65,78-89 |
| No tray icon and no taskbar entry; the cross only hides the bar | Search TrayIcon/NotifyIcon: 0 hits; ShowInTaskbar=False at BarWindow.axaml:7; Quit is in Settings | Bar/BarWindow.axaml:7 ; App.axaml.cs:68 |
| Esc: close recent list, cancel a question or capture, hide the bar, or with a web panel leave web mode | One key, several results | src/NoMercy.Share.Core/Bar/BarViewModel.cs:220-235 |
| A running recording keeps the bar on screen after the cross | IsNeeded is true while IsRecording | Bar/BarWindow.axaml.cs:119-122,387-395 |
| The recording border may show fewer than 4 sides | Sides inside the recorded rectangle hide when the border cannot be kept out of captures | Recording/RecordingBorderWindow.axaml.cs:43-62 |
| A second start or the browser host never applies an update | SetAutoApplyOnStartup only without native-host origin and no running copy | Program.cs:25-28,50-52 ; VelopackUpdater.cs:27-32 |
| Quit is in Settings, not on the bar | The bar's last button is the cross, tooltip "Hide the bar" | Settings/SettingsWindow.axaml:17 |

## README facts
| Behavior | Exact user-visible text | File:line |
|---|---|---|
| Bar name | window title "NoMercy Share"; automation name "NoMercy Share toolbar" | Bar/BarWindow.axaml:6,12 ; Strings.resx:7,8 |
| Bar buttons in order (tooltips) | "Drag to move the bar"; "Screenshot"; "Record the screen" (recording: "Stop recording"; processing: "Processing video…"); "Capture a web page"; target group; "Recent links"; "Settings"; "Hide the bar" | Bar/BarWindow.axaml:14-106 ; Strings.resx:9,13,24-30 |
| Target group | Screenshot/Record: "Area", "Window", "Full screen". Web: "Full page", "Visible area", "One element". Record mode adds Microphone and Desktop audio toggles and "Start" | Bar/BarWindow.axaml:47-96 ; Strings.resx:14-19,198-200 |
| Record button states | Recording: a dot and the elapsed time. Processing: "Processing video…" and a moving bar | Bar/BarWindow.axaml:32-38 |
| Choice panel | Picture: "Screenshot copied", "Copy link", "Done". Video: "Recording saved", same buttons. Nothing uploads until Copy link | Bar/BarWindow.axaml:129-139 ; Core/Bar/CaptureChoice.cs:14 ; Strings.resx:140-144 |
| Region picker | Frozen picture of each monitor, dimmed outside the selection, cross cursor, accent edge, size label "{0} × {1}". Left drag selects; release or Enter confirms; Esc cancels; a click with no drag selects nothing | Region/RegionOverlayWindow.axaml:4-14 ; .axaml.cs:59-118,150 ; Strings.resx:113,115 |
| Bar at start | Normal start shows the bar on the pointer's screen; --background starts hotkeys with no bar; first open top center of the primary screen, 24 from the top; later opens use the saved position | App.axaml.cs:79-84 ; Program.cs:44 ; Bar/BarWindow.axaml.cs:266-277,317-330 |
| Second start | The second copy tells the running copy and exits; the running copy shows its bar | Program.cs:35-42 ; App.axaml.cs:80 |
| Quit | Settings footer "Quit NoMercy Share" | Settings/SettingsWindow.axaml:17 ; Strings.resx:147 |
| First run folder access | "Windows blocks NoMercy Share from saving in {0}. Allow the app?" with "Allow" and "Not now"; then "Allowed. Restarting NoMercy Share…" or "Allowed. NoMercy Share must restart before it can save there." with "Restart" | App.axaml.cs:77-79 ; Strings.resx:130,132-136 |
| Start with Windows | StartAtSignIn (default true, settings.json only) writes HKCU Run value "NoMercy Share" with --background; false removes it | App.axaml.cs:114-130 ; Platform.Windows/SignInStart.cs:11-15,30-39 ; ShareDefaults.cs:177,191 |
| Recording border | 3-unit accent border (#0BD8B6 dark), 2 units outside the recorded rectangle; clicks pass through; kept out of the capture; shows while a rectangle is reported | Recording/RecordingBorderWindow.axaml.cs:9-18,43-62 ; Recording/RecordingBorderPresenter.cs |
| Web page panel | "Capture a web page"; "Pages open signed out."; fields "Address", "CSS selector" (One element), "Width" with "Phone", "Tablet", "Desktop", "1080p", "1440p", "4K" as "{0} ({1} px)"; "Capture" (Enter too) | WebCapture/WebCapturePanel.axaml:11-41 ; Strings.resx:192-215 |
| Recent links | Empty: "No links yet. Capture something to share it."; row buttons "Copy link", "Open in browser", "Delete"; Delete asks "Delete from the host?" | Bar/RecentPanel.axaml:11,38-46 ; Strings.resx:171-175 |
| Update | Checks at start and every 6 hours; "NoMercy Share {0} is ready. It installs at the next start."; installs after exit, silent, restarts | App.axaml.cs:98-112 ; VelopackUpdater.cs:15-32 ; Strings.resx:131 ; ShareDefaults.cs:181 |
| Uninstall | Removes the Run entry (only this copy's) and the Edge/Chrome native host registration; settings and captures stay | Program.cs:27 ; Uninstall.cs:10-35 |
| Settings window | Title "NoMercy Share settings"; rail "General", "Sharing", "Hotkeys", "Recording"; footer "Quit NoMercy Share", "Cancel", "Save" | Settings/SettingsWindow.axaml:6,17,20-21 ; Strings.resx:31,33-36,147 |
