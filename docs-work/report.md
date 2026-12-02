# Report: README refresh

Status: INCOMPLETE by the atlas gates. The README row did not reach ACCEPTED, and the owner's delegate accepted it by hand.

- G0 scope, G1 coverage (202 of 202 source files), G2 map, G2a surfaces (23) and G2b voice passed.
- Preflight passed: 15 of 15 local links exist, and the installer URL returned 200.
- The blind reader (haiku) ran 9 rounds on the README. Each round failed on 2 to 4 new voice findings, and some contradicted earlier rounds (one asked to define "webhook", another said there were too many words). The fact-checker and `check_batch --final` were not run.
- Decision by the engineering lead (the owner's delegate): the loop was not converging, so the page was taken out of it. The lead read the page against the code facts in slices/app.md, platform.md and core-*.md. Then the lead made three edits:
  - split two bullets that had run together;
  - put back the graphics-card encoder line, which the owner asked for this week;
  - added the moving recording border.
  All local links and both guide anchors were checked present.
- Follow-ups are in issues.md: docs/guide.md still describes a Copy image button, captions a picture "Link copied", and omits the click-outside close, the GPU encoders and the moving border.
- Skill finding 6, for skill-findings.md: the reader role has no stop rule for findings that churn between rounds. A cap of two rounds, after which the fact-checker decides, would have ended this run.
