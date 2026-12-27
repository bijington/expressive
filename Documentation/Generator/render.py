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
    return esc(item["signature"] if "signature" in item else "  ·  ".join(item["tags"]))


counts = [sum(e["kind"] == kind for e in entries) for kind in ("Function", "Operator")]
body = f"""<p class="eyebrow">Language reference</p>
<h1>Functions &amp; operators</h1>
<p>Explore {counts[0]} functions and {counts[1]} operators. Each example runs against the library when this site is built.</p>
<p><a href="guide.html">Start with your first formula →</a> &nbsp; <a href="precedence.html">Compare operator precedence →</a></p>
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

parameters = {
    "value": "Input expression to evaluate.",
    "text": "String to inspect or transform.",
    "format": "A .NET format string interpreted using the context culture.",
    "date": "A date and time, for example #2024-02-28#.",
    "start": "Zero-based position in the original text.",
    "length": "Number of characters to extract.",
    "width": "Target width including the original text.",
    "character": "Nonempty text. The first character supplies the padding.",
    "condition": "Boolean expression that selects the result.",
    "whenTrue": "Expression to evaluate when the condition is true.",
    "whenFalse": "Expression to evaluate when the condition is false.",
    "candidate": "A possible match for the first argument.",
    "number": "Numeric expression.",
    "base": "Base of the calculation.",
    "digits": "Integer number of decimal places, from 0 to 15.",
    "radians": "Angle in radians. Convert degrees with degrees * PI() / 180.",
    "ratio": "Numeric input to the inverse trigonometric function.",
    "power": "Exponent applied to Euler’s number.",
    "exponent": "Power to which the base is raised.",
    "dividend": "Number being divided.",
    "divisor": "Number to divide by.",
    "minimum": "Lower bound, inclusive for integer inputs.",
    "maximum": "Upper bound, exclusive for integer inputs.",
    "prefix": "Text to look for at the start.",
    "suffix": "Text to look for at the end.",
    "pattern": "A .NET regular expression.",
}


def arguments(item):
    names = item["signature"].partition("(")[2][:-1]
    if not names:
        return "<p>No arguments. Include the empty parentheses.</p>"
    result = "<dl>"
    for token in names.split(", "):
        if token == "...":
            result += "<dt>…</dt><dd>Repeat the preceding argument as needed.</dd>"
            continue
        name = token.strip("[]")
        description = parameters.get(name)
        if item["name"].endswith("Between"):
            description = "Starting date and time." if name == "start" else "Ending date and time."
        elif item["name"].startswith("Add") and name != "date":
            unit = "whole " if name in ("months", "years") else ""
            description = f"Signed number of {unit}{name} to add."
        elif item["name"] in ("Contains", "IndexOf") and name == "value":
            description = "The text to find."
        if not description:
            raise ValueError(f"Missing parameter help for {item['name']}.{name}")
        optional = " (optional)" if token.startswith("[") else ""
        result += f"<dt><code>{esc(name)}</code>{optional}</dt><dd>{esc(description)}</dd>"
    return result + "</dl>"


ranks = []
for item in entries:
    kind, category = item["kind"], item["category"]
    body = f"""<a href="./#{group_id(kind, category)}">← {esc(category)} {kind.lower()}s</a>
    <h1>{esc(item["title"])}</h1><p>{esc(item["summary"])}</p>
    <pre>{syntax(item)}</pre>"""
    if kind == "Function":
        body += f'<h2>Arguments · {item["arity"]}</h2>' + arguments(item)
        if item["note"]:
            body += f'<aside>{esc(item["note"])}</aside>'
    else:
        rank = item["rank"]
        ranks.append((rank, item, ""))
        body += f'<p>Precedence <strong>{rank}</strong>'
        if item["prefix"] != rank:
            ranks.append((item["prefix"], item, " (prefix)"))
            body += f' between operands, <strong>{item["prefix"]}</strong> as a prefix'
        body += '. <a href="precedence.html">Compare all operators</a></p>'
    body += "<h2>Examples</h2>"
    for i, sample in enumerate(item["examples"]):
        key = f'{item["id"]}-{i}'
        examples[key] = sample["formula"]
        body += f"""<div class="sample"><code>{esc(sample["formula"])}</code>
        <p>Result &nbsp; <strong>{esc(sample["display"])}</strong> · {esc(sample["type"])}</p>
        <a href="../playground/?example={key}">Try in playground →</a></div>"""
    body += """<p class="muted">Examples use the invariant culture and default options.
    The type shown is the result of this example. Other input types can produce different results.</p>"""
    related = [link(other) for other in groups[(kind, category)] if other != item]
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
page("guide.html", "Getting started", (assets / "guide.html").read_text())
(destination / "examples.json").write_text(json.dumps(examples, ensure_ascii=False), encoding="utf-8")
print(f"Rendered {counts[0]} functions, {counts[1]} operators and {len(examples)} examples.")
