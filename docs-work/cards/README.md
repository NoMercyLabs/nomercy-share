Route: /README
Reader: A person with a Windows PC who wants to show someone what is on their screen. They know screenshots, clipboards and chat links; they have not seen this app and may not know what a webhook or an S3 bucket is.
Type: concept
Arrives-with: Is this the tool for sending a friend a screenshot or a clip, how do I start, and what should I know before I trust it?
Goal: The reader knows what NoMercy Share does, installs it, takes a first screenshot, and knows how to get a link and what that link exposes.
Success: They can name the three things they can capture, the exact words on the box after a screenshot, the hotkey that starts it, and what is uploaded and when.
Application-case: A reader who uses the Windows Snipping Tool today wants to know what changes for them and whether their screenshots leave their PC.
Prerequisites: A Windows PC (64-bit). No account and no setup for the first screenshot; a Discord webhook or S3-compatible storage only for links.
Project-root: C:\Projects\.work\share-readme
Built-root: docs-work/rendered
Rendered: docs-work/rendered/README/index.html
Voice: docs-work/voice.md
Must know:
- choice-box | After a screenshot the box under the bar reads "Screenshot copied" with the buttons Copy link and Done; there is no Copy image button, because the picture is already on the clipboard. | src/NoMercy.Share.App/Bar/BarWindow.axaml:130-139
- copied-at-once | With a share host set up, a screenshot is put on the clipboard at once and the box waits only for a link. | src/NoMercy.Share.Core/Bar/BarViewModel.cs:817-826
- click-outside | A click outside the box after a screenshot closes it; the box after a recording stays until Done. | src/NoMercy.Share.App/Bar/BarWindow.axaml.cs:78-89
- video-box | After a recording the box reads "Recording saved" with Copy link and Done. | src/NoMercy.Share.Core/Bar/CaptureChoice.cs:14
- hotkeys | The default hotkeys are Win+Shift+S for the bar, Ctrl+PrintScreen for an area, PrintScreen for the full screen, Alt+PrintScreen for a window and Shift+PrintScreen for a recording; an empty value turns one off. | src/NoMercy.Share.Core/Settings/ShareDefaults.cs:123-132
- discord-limit | Discord takes files up to 10 MB by default; recordings are compressed to fit; a larger file is refused and not sent. | src/NoMercy.Share.Core/Settings/ShareDefaults.cs:36-39
- window-recording | A window recording records that window's own picture, so a window in front of it does not show. | src/NoMercy.Share.Platform.Windows/WindowFramePump.cs:8-10
- keeps-running | The app starts hidden with Windows and the cross only hides the bar; Quit NoMercy Share is in Settings. | src/NoMercy.Share.App/Settings/SettingsWindow.axaml:17
- ffmpeg | Recording needs FFmpeg and the app offers to download it when it is missing. | src/NoMercy.Share.Core/Bar/BarViewModel.cs:780-786
- web-browser | Web page capture needs Edge or Chrome and opens pages signed out. | src/NoMercy.Share.Platform.Windows/BrowserLocator.cs:1-32
- updates | The app checks for an update at start and every 6 hours (the page says "from time to time") and installs it at the next start. | src/NoMercy.Share.App/App.axaml.cs:98-112
Moves elsewhere:
- none
Checks:
- render: ["python", "docs-work/render.py"]
- local-links: ["python", "-c", "import pathlib, re, sys; t = pathlib.Path('README.md').read_text(encoding='utf-8'); m = re.findall(r'\\]\\((?!https?:|#)([^)#]+)', t); bad = [p for p in m if not pathlib.Path(p).exists()]; print(len(m), 'local links checked, missing:', bad); sys.exit(1 if bad or not m else 0)"]
