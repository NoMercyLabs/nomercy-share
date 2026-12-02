# Voice

Reader: a person with a Windows PC who wants to show someone what is on their screen. They know what a screenshot, a chat link and a clipboard are. They do not know this app, a webhook or an S3 bucket. Language: English, American spelling, short sentences, plain words (one reader of this repository is dyslexic, so one idea per sentence and no filler).

Owner's choices on the writing (2026-12-02): none beyond "correct it". The README rewritten on 2026-11-28 is the baseline voice: warm, direct, the reader addressed as "you". The passages below are the target, not copies of it: the second agent found the old text broke its own rules in three places, and these passages are the corrected form.

Rules that follow from it:
- Say what the reader sees and does. Words on screen are bold (**Copy link**, **Done**). A short lead-in on a "Good to know" item may be bold too.
- A limit sits next to the choice it affects, with its number and what the reader can do about it.
- A consequence comes before the action it belongs to.
- One action per step, one idea per sentence.
- No sentence about the page itself.
- A fact earns its place only if the reader would act differently for knowing it.

## Passages (target voice)

1. A task:
   "With the app running, press `Win+Shift+S`. The screen freezes and dims. Drag over what you want to show, then let go. The picture is already on your clipboard, so paste it anywhere."
   Why: each step is one action and the last sentence names the result the reader can see.

2. A setting with a limit:
   "Discord takes files up to 10 MB by default. Recordings are compressed to fit. A larger screenshot is not sent, so choose a smaller area or use your own storage."
   Why: the number, the surprise (a video shrinks, a picture does not) and the way out come in three short sentences, in the row where the reader picks Discord.

3. A behavior that surprises:
   "**It keeps running.** After you have run it once, NoMercy Share starts hidden with Windows, so its hotkeys always work. The cross only hides the bar. To quit, open **Settings** and click **Quit NoMercy Share**."
   Why: it names what the reader would not assume (the app stays alive after the cross), the reason (hotkeys need a running app) and the way to quit.

## Second agent's challenge

A haiku reader checked the first version of these passages against README.md on 2026-12-02. Findings applied: passage 1 quoted a line inexactly and joined two actions; passage 2 gave no action and joined two ideas; passage 3 left out how to quit; the rules list contradicted the old README on bold text and on the order of the Discord limit. Verdict on the first version: CHANGES. This corrected version is judged again by the reader of the finished page.
