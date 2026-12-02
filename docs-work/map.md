# Documentation map

**Scope:** the NoMercy Share README and the pictures it shows. The owner asked for it to be corrected because its pictures and probably its text were out of date.
**Audience:** a person with a Windows PC who wants to show someone what is on their screen. They know what a screenshot and a chat link are. They have not heard of this app, and they may not know what a webhook or an S3 bucket is.
**Destination:** `README.md` at the repository root, shown on GitHub. Detail stays in `docs/guide.md` and the other docs pages, which are out of scope and only linked.
**Conventions:** American English; Simplified-clear short sentences; a heading never mixes words with a code span (check_docs.py style); pictures live in `docs/images/` and come from `tools/NoMercy.Share.Screenshots`.

## Excluded

- `src/NoMercy.Share.Core/Strings.resx`: not a source file the checker counts; its texts are quoted where the README needs them.

## Pages

| Page | Tier | Job | Owns | Assumes | Links to | Covers | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| /README | introduce | Tell a new reader what NoMercy Share does, get them to a first screenshot and a first link, and say what to know before they trust it. | bar; copy link; first screenshot | - | - | src/NoMercy.Share.App; src/NoMercy.Share.Core; src/NoMercy.Share.Platform.Windows; src/NoMercy.Share.Storage.Discord; src/NoMercy.Share.Storage.S3 | planned |
