# Expressive

[![Build and tests](https://github.com/bijington/expressive/actions/workflows/dotnet-core.yml/badge.svg?branch=main)](https://github.com/bijington/expressive/actions/workflows/dotnet-core.yml)
[![Performance checks](https://github.com/bijington/expressive/actions/workflows/benchmarks.yml/badge.svg?branch=main)](https://github.com/bijington/expressive/actions/workflows/benchmarks.yml)
[![Trimming and Native AOT](https://github.com/bijington/expressive/actions/workflows/playground-aot.yml/badge.svg?branch=main)](https://github.com/bijington/expressive/actions/workflows/playground-aot.yml)

Expressive evaluates formulas in .NET applications. Write the formula once, supply typed values from C#, and get a result of the type you specify. The library targets .NET Standard 2.0 and .NET 10.

**[Try the browser playground](https://bijington.github.io/expressive/playground/)** · [Functions and operators](https://bijington.github.io/expressive/docs/) · [Migration guide](Documentation/TypedMigration.md)

## Evaluate a formula

The typed API is available in this repository. [ExpressiveParser 3.0.1](https://www.nuget.org/packages/ExpressiveParser/3.0.1) predates it. To try the examples, clone this repository and run the following from its root with the .NET 11 SDK and .NET 10 runtime installed.

```sh
dotnet new console -n OrderDemo -f net10.0
dotnet add OrderDemo/OrderDemo.csproj reference Source/Expressive/Expressive.csproj
```

Replace `OrderDemo/Program.cs` with this example. It applies a 10% discount when the order qualifies.

```csharp
using Expressive;
using Expressive.Typed;
using System;
using System.Collections.Generic;

var total = new Expression<decimal>(
    "If([Discounted], [Price] * 0.9, [Price]) * [Quantity]");

var order = new Dictionary<string, ExpressiveValue>
{
    ["Price"] = 10m,
    ["Quantity"] = 3,
    ["Discounted"] = true
};

decimal discounted = total.Evaluate(order); // 27
order["Discounted"] = false;
decimal regular = total.Evaluate(order);    // 30
Console.WriteLine($"{discounted} / {regular}");
```

Run `dotnet run --project OrderDemo`.

`Expression<decimal>` specifies the expected result. Expressive parses the formula on first use and caches it, so you can change the inputs and evaluate it again. `ExpressiveValue` holds supported scalar values without boxing. Formula syntax, variable names and result types are checked at runtime.

## Bind a C# model

When the inputs are known at build time, the [optional source generator](Source/Expressive.Generators/README.md) maps properties to variables without reflection. In `OrderDemo/OrderDemo.csproj`, add this reference alongside the existing project reference.

```xml
<ProjectReference Include="../Source/Expressive.Generators/Expressive.Generators.csproj"
                  OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
```

Replace `Program.cs` with the following code and run the project again.

```csharp
using Expressive;
using Expressive.Typed;
using System;

var total = new Expression<Order, decimal>(
    "If([Discounted], [Price] * 0.9, [Price]) * [Quantity]");

decimal discounted = total.Evaluate(new Order(10m, 3, true)); // 27
Console.WriteLine(discounted);

[ExpressiveModel]
public readonly partial record struct Order(decimal Price, int Quantity, bool Discounted);
```

You can also implement `IExpressiveModel` directly. Both approaches support reflection-free variable lookup for Native AOT.

## Performance and allocations

These [BenchmarkDotNet results](Documentation/Performance/Typed/Validation.md) measure repeated evaluation of the discounted order above with the expression and inputs already prepared.

| Input | .NET 10 median | .NET 11 median | Allocated per call (both) |
| --- | ---: | ---: | ---: |
| Generated model | 82.5 ns | 81.5 ns | 0 B |
| Typed dictionary | 113.6 ns | 99.4 ns | 0 B |

These short runs used an Apple M1 on macOS arm64 at commit `9bf7954`. Creating inputs, compiling a formula, producing strings and calling custom extensions can allocate. [Run the benchmarks](Source/Expressive.Benchmarks/README.md) to measure your environment and see the allocation limits checked in CI.

## Explore further

- [Register typed functions and operators](Documentation/Performance/Typed/Extensions.md) on a shared `Context`.
- [Resolve extensions through dependency injection](Source/Expressive.DependencyInjection/README.md) with the optional integration package.
- Run the [MAUI playground](Source/Expressive.Playground/README.md) or [WebAssembly playground](Source/Expressive.Web/README.md) locally.
- [Generate the language reference](Documentation/Generator/README.md) and validate the examples.

## C# formatting

Use braces for control flow, even for a single statement. Place opening braces on a new line and indent with four spaces. The [repository EditorConfig](.editorconfig) also defines spacing, import order and line endings.

Run these commands from the repository root with the .NET 11 SDK to apply the same rules as CI.

```sh
dotnet format style eng/Formatting.csproj --diagnostics IDE0011
dotnet format whitespace eng/Formatting.csproj --no-restore
```

Append `--verify-no-changes` to each command to check without editing files. The formatting project covers C# in `Source` and `Documentation`, including all Playground platforms, without requiring MAUI workloads.

## Releases

See the [release and compatibility plan](Documentation/ReleasePlan.md) for the proposed typed evaluation preview.

Published versions are available from

* [GitHub releases](https://github.com/bijington/expressive/releases/latest)
* [NuGet package](https://www.nuget.org/packages/ExpressiveParser/)

## Test coverage

Run `python3 eng/coverage.py /tmp/expressive-coverage` with the .NET 11 SDK and .NET 10 runtime. Open `index.html` in the output directory for missed lines and branches. Add `--base /path/to/base-checkout` to compare two checkouts. The script installs a pinned Coverlet console tool in a temporary directory.

The coverage workflow measures each production assembly with its own Release test suite. It excludes playground, packaging and browser checks. Generated code compiled into those assemblies counts towards the totals. Pull requests fail if line or branch coverage drops in any assembly. Download the coverage artifact for the HTML report and raw JSON.
