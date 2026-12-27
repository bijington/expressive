# Maintaining the language reference

The Pages workflow builds the guide, search index, one page per registered built-in, the precedence table and a checked list of playground examples. These are static files served under `/expressive/docs/`. The reference remains readable without WebAssembly. JavaScript enables the search filter. Only the playground needs the .NET runtime.

## Preview

Follow the [combined site instructions](../../Source/Expressive.Web/README.md) to test navigation and run the examples in WebAssembly. For a quicker reference-only build, start in the repository root and use a fresh directory.

```sh
output=$(mktemp -d)
dotnet run --project Documentation/Generator -c Release -p:GeneratePackageOnBuild=false -- "$output/reference.json"
python3 Documentation/Generator/render.py "$output/reference.json" "$output/docs"
python3 -m http.server 8172 --bind 127.0.0.1 --directory "$output"
```

Open [the reference](http://127.0.0.1:8172/docs/). The playground links require the combined build. Generated output stays outside the source tree.

## XML documentation

Function and operator pages read their implementation comments directly. See the [XML authoring guide](XmlDocumentation.md) for the schema.

## Adding a built-in

1. Register the implementation in the library. The generator reads the default `Context` at build time. It excludes unregistered classes and application-specific extensions.
2. For a function, document its class with XML comments. Include the signature, argument types and descriptions, return behaviour and runnable examples. Use simple implementation names such as `FloorFunction` for related entries.
3. For an operator, document its class with the same XML schema. Give the primary syntax and include a runnable example for each alias and prefix form. Append new examples to keep existing links stable. The generator reads all registered tags and asks the implementation for its precedence with and without a preceding operand.
4. Choose reproducible examples that can run with default options and no supplied variables. The generator evaluates each formula with invariant culture and records its actual result and CLR type. Keep the first example stable because the playground uses its entry name and example index in links. The Pages workflow also checks the Pow example in Chrome.
5. Run the full build. The build checks each example against its documented result and CLR type. Review changes to expectations alongside implementation changes.

The public metadata supplies function names and operator tags. It does not expose formal function signatures. The generator checks the documented argument counts against the existing `ValidateParameterCount(parameters, exact, minimum)` calls and derives function categories from the implementation paths. A change to that pattern or the file naming convention needs a corresponding update in the generator. Missing or obsolete guides, invalid examples, missing source files and broken internal links fail the build.

The [existing wiki](https://github.com/bijington/expressive/wiki) remains available. The Pages build uses only versioned repository sources and does not fetch or modify the wiki. Edit [guide.html](guide.html) for the getting-started tutorial.

The [DI guide](dependency-injection.html) embeds the [package consumer sample](../../eng/PackageConsumer/DependencyInjectionSample.cs). Edit the C# file to change the displayed example. Run `bash eng/check-packages.sh` to compile and execute it against locally packed dependencies.
