#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
target=$(mkdir -p "$1" && cd "$1" && pwd)
temp=$(mktemp -d)
trap 'rm -rf "$temp"' EXIT
git archive "${2:-origin/gh-pages}" | tar -xf - -C "$target"
test -f "$target/index.html"
dotnet publish Source/Expressive.Web -c Release -p:GeneratePackageOnBuild=false -o "$temp/web"
mkdir "$target/playground"
cp -R "$temp/web/wwwroot/." "$target/playground/"
dotnet run --project Documentation/Generator -c Release -p:GeneratePackageOnBuild=false -- "$temp/reference.json"
python3 Documentation/Generator/render.py "$temp/reference.json" "$target/docs"
python3 - "$target/index.html" <<'PY'
from pathlib import Path
import sys
page = Path(sys.argv[1])
html = page.read_text()
marker = '<section id="main_content">'
if marker not in html:
    raise SystemExit("Check the homepage template before deploying")
page.write_text(html.replace(marker, marker + '\n<p><a href="playground/">Try the interactive Expressive playground</a> · <a href="docs/">Read the documentation</a></p>', 1))
PY
python3 Documentation/Generator/check.py "$target"
node eng/check-web.mjs "$target/playground" "$temp/reference.json"
