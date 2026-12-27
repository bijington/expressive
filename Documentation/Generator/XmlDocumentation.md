# Documenting built-ins with XML

The new schema lives on the implementation class. The generator reads C# source comments at build time in Debug and Release. The library does not reference the generator. The first examples are [RoundFunction](../../Source/Expressive/Functions/Mathematical/RoundFunction.cs) and [MultiplyOperator](../../Source/Expressive/Operators/Multiplicative/MultiplyOperator.cs).

All registered functions must supply XML documentation. The generated catalogue supplies the function pages, including the parameter types and descriptions, return values, examples and related entries. Operator migration is opt-in through a class-level `<syntax>` or `<argument>` element. The operator templates still supply published pages.

## Functions

Place consecutive `///` lines directly above the class declaration. For a class named `RoundFunction`, the expected function name is `Round`.

```xml
/// <summary>Rounds a number to a specified number of decimal places.</summary>
/// <syntax>Round(number, digits)</syntax>
/// <argument name="number" type="Number">The value to round.</argument>
/// <argument name="digits" type="Integer">The number of decimal places, from 0 to 15.</argument>
/// <returns>The rounded value as a Double.</returns>
/// <remarks>Midpoint ties go to the nearest even neighbour.</remarks>
/// <example><code>Round(2.5, 0)</code></example>
/// <example><code>Round(3.14159, 2)</code></example>
/// <seealso cref="FloorFunction"/>
```

| Element | Meaning |
| --- | --- |
| `summary` | Required plain-text description of the operation. |
| `syntax` | Required display signature. List arguments in declaration order, separated by a comma and space. |
| `argument` | One per input. Give a unique identifier in `name`, a human-readable type label in `type` and a description as text. |
| `returns` | Required description of the output, including type-dependent behaviour when relevant. |
| `remarks` | Optional notes about boundaries, rounding, culture or null handling. |
| `example` | At least one. Put a complete, reproducible formula inside a single `code` child. The Pages build runs it with default options and invariant culture. |
| `seealso` | Optional, repeatable. Use a C# implementation type in `cref`. The generator preserves the reference as written. |

Use `<argument>` for expression-language inputs. The C# evaluation methods receive an array, so C# method parameter tags would describe a different contract.

- Zero arguments use `PI()` and no argument elements.
- Optional inputs follow required inputs. Use `optional="true"` on the final argument of `Date(value, [format])`.
- A repeatable input comes last. Use `repeatable="true"` on the value argument of `Sum(value, ...)`.
- Text and formulas must be valid XML. Write `&amp;` for an ampersand and `&lt;` for a less-than sign.

## Operators

Follow the same schema. Separate operands and the primary operator symbol with spaces. Use `left * right` for a binary operator, `! value` for a prefix operator and a single literal token for a grouping delimiter. Declare each named operand once in syntax order. Use remarks and additional examples for alternate forms such as unary minus. The runtime registry remains the authority for aliases and precedence.

## Build and validation

The [shared MSBuild import](../../Source/Expressive.Documentation.Generators/Documentation.targets) supplies function and operator sources as additional files to a Roslyn incremental generator. It emits an internal `Expressive.Documentation.BuiltInDocumentation.Entries` catalogue in the consuming project. The documentation tool and generator tests import it. Consumers require no XML parser at runtime.

- **EXPDOC001** reports malformed XML, missing descriptions or examples, invalid argument declarations and signature mismatches.
- **EXPDOC002** reports duplicate implementation names.
- The compiler checks structure. The documentation tool evaluates the examples separately. Use the test suite for assertions about expected results.

From the repository root, run

```sh
dotnet test Source/Expressive.Documentation.Generators.Tests -c Release -p:GeneratePackageOnBuild=false
dotnet run --project Documentation/Generator -c Release -p:GeneratePackageOnBuild=false -- /tmp/expressive-reference.json
```
