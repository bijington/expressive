#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
feed=$(mktemp -d)
trap 'rm -rf "$feed"' EXIT
version=0.0.0-local
for project in Expressive Expressive.Generators Expressive.DependencyInjection; do
  dotnet pack "Source/$project" -c Release -o "$feed" -p:GeneratePackageOnBuild=false -p:Version="$version"
done
# Isolate the consumer from cached builds of the same package version.
export NUGET_PACKAGES="$feed/cache"
dotnet restore eng/PackageConsumer --source "$feed" --source https://api.nuget.org/v3/index.json -p:ConsumerVersion="$version"
for package in ExpressiveParser ExpressiveParser.Generators ExpressiveParser.DependencyInjection; do
  id=$(echo "$package" | tr '[:upper:]' '[:lower:]')
  cmp "$feed/$package.$version.nupkg" "$NUGET_PACKAGES/$id/$version/$id.$version.nupkg"
done
dotnet run --project eng/PackageConsumer -c Release --no-restore -p:ConsumerVersion="$version"
