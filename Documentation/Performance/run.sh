#!/bin/sh
set -eu
cd "$(dirname "$0")"
work=$(mktemp -d)
echo "Temporary benchmark directory $work"
cp Program.cs "$work"
git -C ../.. archive 81b2b93 Source/Expressive | tar -x -C "$work"
mv "$work/Source/Expressive" "$work/lib"
cd "$work"
cat > Bench.csproj <<'PROJECT'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <DefaultItemExcludes>$(DefaultItemExcludes);lib/bin/**;lib/obj/**</DefaultItemExcludes>
  </PropertyGroup>
</Project>
PROJECT
bench() {
    echo "$1"
    dotnet build --disable-build-servers -p:NuGetAudit=false -c Release --nologo -v:q
    DOTNET_TieredCompilation=0 dotnet bin/Release/net11.0/Bench.dll
}
bench baseline
# Cumulative experiments in the temporary copy only.
python3 - <<'PY'
from pathlib import Path
def edit(file, old, new):
    p = Path('lib', file+'.cs')
    s = p.read_text()
    assert s.count(old)==1, old
    p.write_text(s.replace(old,new))
edit('Tokenisation/KeywordTokenExtractor','this.keywords = keywords;', 'this.keywords = System.Linq.Enumerable.ToArray(keywords);')
PY
bench snapshot
python3 - <<'PY'
from pathlib import Path
p = Path('lib/Tokenisation/KeywordTokenExtractor.cs')
s = p.read_text()
i = s.index('var lookAhead')
j = s.index('return new Token',i)
p.write_text(s[:i]+'''if (possibleName.Length > expressionLength - currentIndex ||
                    string.Compare(expression, currentIndex, possibleName, 0, possibleName.Length, context.ParsingStringComparison) != 0)
                    continue;
                var lookAhead = expression.Substring(currentIndex, possibleName.Length);
                '''+s[j:])
p = Path('lib/Expressions/Binary/BinaryExpressionBase.cs')
s = p.read_text()
i = s.index('            IList<object> lhsParticipants')
j = s.index('            var rhsResult',i)
k = s.index('            if (lhsResult is ICollection leftCollection)',j)
p.write_text(s[:i]+s[j:k]+s[i:j]+s[k:])
PY
bench "snapshot + indexed comparisons + deferred lists"
python3 - <<'PY'
from pathlib import Path
for name in ('Plus','Subtract'):
    p = Path('lib/Operators/Additive/'+name+'Operator.cs')
    s = p.read_text()
    i = s.index('            var remainingTokensCopy')
    j = s.index('\n        }',i)
    p.write_text(s[:i]+'            return true;'+s[j:])
PY
bench "previous changes + no additive queue copies"
