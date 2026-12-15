#!/bin/sh
set -eu
cd "$(dirname "$0")"
work=$(mktemp -d)
echo "Temporary benchmark directory $work"
cp Program.cs "$work"
git -C ../../.. archive 81b2b93 Source/Expressive | tar -x -C "$work"
mv "$work/Source/Expressive" "$work/lib"
cp IntegerEvaluation.cs "$work/experiment.txt"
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
    dotnet build --disable-build-servers -p:NuGetAudit=false -c Release --nologo -clp:ErrorsOnly
    DOTNET_TieredCompilation=${DOTNET_TieredCompilation:-0} dotnet bin/Release/net11.0/Bench.dll
}
bench baseline
python3 - <<'PY'
from pathlib import Path
p = Path('lib/Expressions/Binary/BinaryExpressionBase.cs')
s = p.read_text()
i = s.index('            IList<object> lhsParticipants')
j = s.index('            var rhsResult',i)
k = s.index('            if (lhsResult is ICollection leftCollection)',j)
p.write_text(s[:i]+s[j:k]+s[i:j]+s[k:])
PY
bench deferred
cp experiment.txt IntegerEvaluation.cs
python3 - <<'PY'
from pathlib import Path
p = Path('lib/Expressions/Binary/BinaryExpressionBase.cs')
p.write_text(p.read_text().replace('abstract class BinaryExpressionBase','abstract partial class BinaryExpressionBase'))
p = Path('lib/Expression.cs')
s = p.read_text()
target = 'return (T)this.Evaluate(variables);'
assert s.count(target) == 1
p.write_text(s.replace(target, '''if (typeof(T) == typeof(int))
                {
                    this.CompileExpression();
                    var values = ApplyStringComparerSettings(variables, this.context.ParsingStringComparer);
                    return (T)(object)Expressions.Binary.BinaryExpressionBase
                        .EvaluateInteger(this.compiledExpression, values).AsInt();
                }
                ''' + target))
PY
bench typed
