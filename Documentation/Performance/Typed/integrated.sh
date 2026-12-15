#!/bin/sh
set -eu
cd "$(dirname "$0")"
work=$(mktemp -d)
echo "Temporary benchmark directory $work"
cp Program.cs "$work"
git -C ../../.. archive 81b2b93 Source/Expressive | tar -x -C "$work"
cp -R ../../../Source/Expressive "$work/current"
cd "$work"
cat > Bench.csproj <<'PROJECT'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Program.cs" />
    <Compile Include="$(Library)/**/*.cs" Exclude="$(Library)/obj/**;$(Library)/bin/**" />
  </ItemGroup>
</Project>
PROJECT
for library in Source/Expressive current; do
    echo "$library"
    dotnet build -t:Rebuild --disable-build-servers -p:NuGetAudit=false -p:Library="$library" -c Release --nologo -clp:ErrorsOnly
    DOTNET_TieredCompilation=1 dotnet bin/Release/net11.0/Bench.dll
done
