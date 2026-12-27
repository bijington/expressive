#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
target=$(mkdir -p "$1" && cd "$1" && pwd)
temp=$(mktemp -d)
trap 'rm -rf "$temp"' EXIT
dotnet publish Source/Expressive.Web -c Release -p:GeneratePackageOnBuild=false -o "$temp/web"
mkdir "$target/playground"
cp -R "$temp/web/wwwroot/." "$target/playground/"
dotnet run --project Documentation/Generator -c Release -p:GeneratePackageOnBuild=false -- "$temp/reference.json"
python3 Documentation/Generator/render.py "$temp/reference.json" "$target/docs"
cp Documentation/Generator/home.html "$target/index.html"
python3 Documentation/Generator/check.py "$target"
node eng/check-web.mjs "$target/playground" "$temp/reference.json"
