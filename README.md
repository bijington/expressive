# Expressive

Expressive is a cross-platform expression parsing and evaluation framework. The cross-platform nature is achieved through compiling for `.NET Standard` so it will run on practically any platform.

Explore the [language reference](https://bijington.github.io/expressive/docs/) or the [original wiki](https://github.com/bijington/expressive/wiki). The [documentation generator](Documentation/Generator/README.md) builds the reference from the current library and checks the examples.

See [Choosing an evaluation API](Documentation/TypedMigration.md) for migration examples and compatibility notes.

For scoped application services, see [dependency injection](https://bijington.github.io/expressive/docs/dependency-injection.html) and the [optional integration package](Source/Expressive.DependencyInjection/README.md).

## Usage Example

```csharp
var expression = new Expression("1+2");
var result = expression.Evaluate();
```

For further detail of usage please see the ([Usage wiki page](https://github.com/bijington/expressive/wiki/Usage))

## Playground

Try the [MAUI playground](Source/Expressive.Playground/README.md) or [run the WebAssembly playground](Source/Expressive.Web/README.md) in a browser. The [original online demo](https://bijington.github.io/expressive-playground/) is also available.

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
