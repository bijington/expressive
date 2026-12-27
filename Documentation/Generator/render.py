"""Render the runtime catalogue as a portable, searchable static site."""
from collections import defaultdict
from html import escape as esc
from pathlib import Path
import json
import re
import shutil
import sys

catalogue, destination = map(Path, sys.argv[1:])
entries = json.loads(catalogue.read_text())
destination.mkdir(parents=True, exist_ok=False)
assets = Path(__file__).parent
for asset in ["docs.css", "search.js"]:
    shutil.copy(assets / asset, destination / asset)

repo = "https://github.com/bijington/expressive"
groups = defaultdict(list)
examples = {}

for entry in entries:
    if not Path(entry["path"]).is_file():
        raise ValueError(f"Missing implementation for {entry['name']}")
    entry["id"] = entry["kind"].lower() + "-" + entry["name"].lower()
    entry["title"] = (entry["name"] if entry["kind"] == "Function"
                      else re.sub(r"(?<!^)(?=[A-Z])", " ", entry["name"]))
    groups[(entry["kind"], entry["category"])].append(entry)

if len({item["id"] for item in entries}) != len(entries):
    raise ValueError("Duplicate reference URL")


def page(filename, title, body):
    (destination / filename).write_text(f"""<!doctype html>
<html lang="en"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{esc(title)} · Expressive</title>
<link rel="stylesheet" href="docs.css"></head>
<body>
<header><nav><a class="brand" href="./"><b>ƒₓ</b> Expressive</a>
<a href="guide.html">Guide</a><a href="./">Reference</a>
<a href="../playground/">Playground ↗</a></nav></header>
<main>{body}</main>
<footer>Generated from Expressive’s default registrations · <a href="{repo}/wiki">Original wiki</a> · <a href="{repo}">GitHub</a></footer>
</body></html>""", encoding="utf-8")


def link(item):
    return f'<a href="{item["id"]}.html">{esc(item["title"])}</a>'


def group_id(kind, category):
    return f"{kind}-{category}".lower()


def syntax(item):
    return esc(item["signature"] if item["kind"] == "Function" else "  ·  ".join(item["tags"]))


counts = [sum(e["kind"] == kind for e in entries) for kind in ("Function", "Operator")]
body = f"""<p class="eyebrow">Language reference</p>
<h1>Functions &amp; operators</h1>
<p>Explore {counts[0]} functions and {counts[1]} operators. Each example runs against the library when this site is built.</p>
<p><a href="guide.html">Start with your first formula →</a> &nbsp; <a href="precedence.html">Compare operator precedence →</a> &nbsp; <a href="dependency-injection.html">Dependency injection →</a></p>
<label for="search">Search the reference</label>
<input type="search" id="search" placeholder="Try Round, date, &gt;= or XOR" autocomplete="off">
<p role="status" id="matches"></p><script defer src="search.js"></script>"""
for kind in ("Function", "Operator"):
    body += f'<div class="links"><strong>{kind}s</strong>'
    for k, category in sorted(groups):
        if k == kind:
            body += f'<a href="#{group_id(k, category)}">{esc(category)}</a>'
    body += "</div>"

for (kind, category), members in sorted(groups.items()):
    body += f'<section id="{group_id(kind, category)}"><h2>{esc(category)} {kind.lower()}s</h2>'
    for item in members:
        body += f"""<article data-group="{esc(category)} {kind}">
        <div>{link(item)}<code>{syntax(item)}</code></div>
        <span>{esc(item["summary"])}</span></article>"""
    body += "</section>"
page("index.html", "Functions and operators", body)

def arguments(item):
    if not item["arguments"]:
        return "<p>No arguments. Include the empty parentheses.</p>"
    result = "<dl>"
    for arg in item["arguments"]:
        labels = [esc(arg["Type"])]
        if arg["Optional"]:
            labels.append("optional")
        if arg["Repeatable"]:
            labels.append("repeatable")
        result += f'<dt><code>{esc(arg["Name"])}</code> · {", ".join(labels)}</dt>'
        result += f'<dd>{esc(arg["Description"])}</dd>'
    return result + "</dl>"


implementations = {item["name"] + item["kind"]: item for item in entries}
ranks = []
for item in entries:
    kind, category = item["kind"], item["category"]
    body = f"""<a href="./#{group_id(kind, category)}">← {esc(category)} {kind.lower()}s</a>
    <h1>{esc(item["title"])}</h1><p>{esc(item["summary"])}</p>
    <pre>{esc(item["signature"])}</pre>"""
    if kind == "Function":
        body += f'<h2>Arguments · {item["arity"]}</h2>' + arguments(item)
    else:
        body += '<p>Registered forms &nbsp; ' + ' · '.join(f'<code>{esc(tag)}</code>' for tag in item["tags"]) + '</p>'
        rank = item["rank"]
        ranks.append((rank, item, ""))
        body += f'<p>Precedence <strong>{rank}</strong>'
        if item["prefix"] != rank:
            ranks.append((item["prefix"], item, " (prefix)"))
            body += f' between operands, <strong>{item["prefix"]}</strong> as a prefix'
        body += '. <a href="precedence.html">Compare all operators</a></p>'
        if item["arguments"]:
            body += "<h2>Operands</h2>" + arguments(item)
    body += f'<h2>Returns</h2><p>{esc(item["returns"])}</p>'
    if item["note"]:
        body += f'<aside>{esc(item["note"])}</aside>'
    body += "<h2>Examples</h2>"
    for i, sample in enumerate(item["examples"]):
        key = f'{item["id"]}-{i}'
        examples[key] = sample["formula"]
        body += f"""<div class="sample"><code>{esc(sample["formula"])}</code>
        <p>Result &nbsp; <strong>{esc(sample["display"])}</strong> · {esc(sample["type"])}</p>
        <a href="../playground/?example={key}">Try in playground →</a></div>"""
    body += """<p class="muted">Examples use the invariant culture and default options.
    The type shown is the result of this example. Other input types can produce different results.</p>"""
    references = [implementations[name] for name in item.get("seeAlso", [])]
    if references:
        body += '<h2>See also</h2><div class="links">' + "".join(map(link, references)) + "</div>"
    related = [link(other) for other in groups[(kind, category)] if other != item and other not in references]
    if related:
        body += '<h2>In the same category</h2><div class="links">' + "".join(related) + "</div>"
    body += f'<p><a href="{repo}/blob/main/{item["path"]}">View implementation ↗</a></p>'
    page(item["id"] + ".html", item["title"], body)

body = """<p class="eyebrow">Evaluation order</p><h1>Operator precedence</h1>
<p>Higher numbers bind more tightly. For example, 2 + 3 * 4 gives 14, while (2 + 3) * 4 gives 20.
Use parentheses when mixing operators, especially where Expressive assigns different ranks to familiar pairs such as addition and subtraction.</p>
<p>Grouping tokens mark the limits of a subexpression. Prefix signs start an operand. The table shows the parser’s registered ranks for both forms.</p>"""
for rank, item, suffix in sorted(ranks, key=lambda row: -row[0]):
    body += f'<article><span>{rank} &nbsp; {link(item)}{suffix}</span><code>{syntax(item)}</code></article>'
page("precedence.html", "Operator precedence", body)
sample = (assets.parent.parent / "eng/PackageConsumer/DependencyInjectionSample.cs").read_text()
integration = (assets / "dependency-injection.html").read_text().replace("{{sample}}", esc(sample.rstrip()))
page("dependency-injection.html", "Dependency injection", integration)
page("guide.html", "Getting started", (assets / "guide.html").read_text())
(destination / "examples.json").write_text(json.dumps(examples, ensure_ascii=False), encoding="utf-8")
print(f"Rendered {counts[0]} functions, {counts[1]} operators and {len(examples)} examples.")
