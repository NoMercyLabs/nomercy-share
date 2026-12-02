# Findings about the atlas skill (not applied; the skill was not edited)

1. check_page.py needs a rendered article, and the skill gives no default renderer for a plain Markdown README. This run used Python's Markdown package through a small script (docs-work/render.py). The skill could ship that script.
2. check_docs.py `links` and `style` walk a docs folder, not a README at the repository root. Running them with `--docs .` also walks docs-work. A `--file` option would fit a one-page scope.
3. A card check cannot reference the skill's own scripts portably, because the argv has no variable for the skill directory. The card used only project-local commands.
4. The skill asks for a voice file agreed by two agents before writing. For a one-page README the second agent changed all three passages, which was useful, but the skill does not say how many rounds to run.
6. The reader role has no stop rule for findings that churn: 9 rounds on one README each found new voice nits, some contradicting earlier rounds. A cap of two rounds, after which the fact-checker decides, would end such a loop.
5. The scanner role returns a public-surface table for every internal type. For a README scope that table is almost all unused; a "README facts" section was the useful part and had to be requested in the brief.
