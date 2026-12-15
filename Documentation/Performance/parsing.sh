#!/bin/sh
set -eu
cd "$(dirname "$0")/../.."
work=$(mktemp -d)
echo "Temporary benchmark directory $work"
for version in a2477fe working; do
    target="$work/$version"
    mkdir "$target"
    if [ "$version" = working ]; then
        tar --exclude=bin --exclude=obj -cf - Source/Expressive | tar -xf - -C "$target"
    else
        git archive "$version" Source/Expressive | tar -xf - -C "$target"
    fi
    cp Documentation/Performance/Program.cs "$target"
    cat > "$target/Bench.csproj" <<'PROJECT'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
  </PropertyGroup>
</Project>
PROJECT
    echo "$version"
    (cd "$target" && dotnet build --disable-build-servers -c Release -v:q && DOTNET_TieredCompilation=0 dotnet bin/Release/net11.0/Bench.dll)
done
