# Formula language services

This optional .NET 10 project supplies the playground's editing features. The dependency runs from the editor to Expressive. The core project, compiler, evaluator and core NuGet package have no editor dependency.

```csharp
using Expressive;
using Expressive.Editor;

var context = new Context(ExpressiveOptions.None);
var language = new FormulaLanguage(context, new[] { "Price", "Quantity" });
var help = language.Assist("If([Pri", 7);
```

Construct the service once after registering extensions. It snapshots function names and operator tags. Call `Scan` for highlighting alone or `Assist` for highlighting, diagnostics, signature help and suggestions. Offsets are UTF-16 indices. Replace the half-open range `[Start, End)` with `Insert`, then place the caret at `Caret`. Keep a revision number to ignore stale responses.

Analysis targets the playground's exact-case names and invariant decimal separator. It tolerates incomplete formulas and never invokes callbacks. The scanner recognises ordinary identifiers and symbolic operators. Custom token capture, arbitrary function names, alternate culture settings and all parser errors are outside its scope. Diagnostics are advisory, particularly for variables in lazy branches. Explicit evaluation remains authoritative.

## XML help

The editor imports the [documentation generator](../../Documentation/Generator/XmlDocumentation.md) at build time. Both playgrounds load the generated tooltip catalogue once when the editor connects. No XML is parsed while typing. Use `language.Help.TryGetValue(suggestion.Label, out var guide)` to retrieve syntax, a summary, return information and remarks. Registered operator aliases share their guide.

`Assist` returns the innermost call’s signature and a `ParameterHelp` string with the active parameter’s type and description. Optional and repeatable inputs are marked. Undocumented functions keep their completion labels and numeric argument hints. The context exposes only function names, so pass any replaced built-in names to the third constructor argument, for example `new FormulaLanguage(context, variableNames, ["Pow"])`. This disables the original help and argument checks for that name.

## Validation

Run `dotnet test Source/Expressive.Editor.Tests -c Release --logger "console;verbosity=detailed"` for the editor tests and cost report. The allocation test exercises each prefix of an order formula for 100 passes after warmup. On Apple M1 with .NET 10 it averaged 4,955 managed bytes and 4.2 microseconds per edit. The 32 KiB average allocation ceiling guards against large regressions. Timing is informational. These numbers exclude JSON, rendering and evaluation.

The [core benchmarks](../Expressive.Benchmarks/README.md) ran separately on .NET 10 and 11. All 22 allocation measurements matched the [pre-editor measurements](../../Documentation/Performance/Typed/Validation.md), including zero bytes for each cached typed case. Short-run timing differences included a 5% higher median for .NET 11 cached dictionary evaluation. The core and benchmark source trees were identical across the comparison.

The headless playground verifies the source-generated JSON protocol and analysis under trimming and Native AOT. It does not instantiate a WebView. Use the [playground checks](../Expressive.Playground/README.md) for the UI.
