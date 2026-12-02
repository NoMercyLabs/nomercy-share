"""Renders README.md to docs-work/rendered/README/index.html for review only.

The Python Markdown package is found through the ATLAS_MD_PATH environment variable
when it is not installed. The output is wrapped in <main><article>.
"""
import os
import sys
from pathlib import Path

extra = os.environ.get("ATLAS_MD_PATH")
if extra:
    sys.path.insert(0, extra)

import markdown  # noqa: E402

root = Path(__file__).resolve().parent.parent
body = markdown.markdown(
    (root / "README.md").read_text(encoding="utf-8"),
    extensions=["tables", "toc", "fenced_code"],
)
out = root / "docs-work" / "rendered" / "README" / "index.html"
out.parent.mkdir(parents=True, exist_ok=True)
out.write_text("<!doctype html><html><body><main><article>\n" + body + "\n</article></main></body></html>\n", encoding="utf-8")
print(out)
