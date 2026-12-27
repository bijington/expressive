"""Check local navigation, page fragments and playable example keys before deployment."""
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import urlsplit, parse_qs
import json
import sys


class Links(HTMLParser):
    def __init__(self, page):
        super().__init__()
        self.links = []
        self.ids = set()
        self.feed(page.read_text())

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if "id" in attrs:
            self.ids.add(attrs["id"])
        for attr in ("href", "src"):
            if attr in attrs:
                self.links.append(attrs[attr])


site = Path(sys.argv[1]).resolve()
docs = site / "docs"
examples = json.loads((docs / "examples.json").read_text())
pages = {p: Links(p) for p in [site / "index.html", *docs.glob("*.html"), site / "playground/index.html"]}
linked = set()
for page, parsed in pages.items():
    for link in parsed.links:
        url = urlsplit(link)
        if url.scheme or url.netloc:
            continue
        target = (page.parent / url.path).resolve() if url.path else page
        if target.is_dir():
            target /= "index.html"
        if not target.is_file() or (url.fragment and url.fragment not in pages[target].ids):
            raise ValueError(f"Broken link on {page.name}: {link}")
        linked.update(parse_qs(url.query).get("example", []))
if linked != examples.keys():
    raise ValueError(f"Mismatched playground links: {linked ^ examples.keys()}")
print(f"Checked navigation on {len(pages)} pages.")
