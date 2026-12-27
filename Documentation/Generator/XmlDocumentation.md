# Documenting built-ins with XML

The schema lives on the implementation class. The generator reads C# source comments at build time in Debug and Release. The library does not reference the generator. The first examples are [RoundFunction](../../Source/Expressive/Functions/Mathematical/RoundFunction.cs) and [MultiplyOperator](../../Source/Expressive/Operators/Multiplicative/MultiplyOperator.cs).

Every registered function and operator must have an XML guide. The generator reads class-level documentation containing `<syntax>` or `<argument>`. The Pages build checks coverage against the default context, so an unregistered implementation such as `ExponentOperator` does not appear in the reference.

## Functions

Place consecutive `///` lines directly above the class declaration. For a class named `RoundFunction`, the expected function name is `Round`.

```xml
/// <summary>Rounds a number to a specified number of decimal places.</summary>
/// <syntax>Round(number, digits)</syntax>
/// <argument name="number" type="Number">The value to round.</argument>
/// <argument name="digits" type="Integer">The number of decimal places, from 0 to 15.</argument>
/// <returns>The rounded value as a Double.</returns>
/// <remarks>Midpoint ties go to the nearest even neighbour.</remarks>
/// <example><code>Round(2.5, 0)</code><expected type="Double">2</expected></example>
/// <example><code>Round(3.14159, 2)</code><expected type="Double">3.14</expected></example>
/// <seealso cref="FloorFunction"/>
```

| Element | Meaning |
| --- | --- |
| `summary` | Required plain-text description of the operation. |
| `syntax` | Required display signature. List arguments in declaration order, separated by a comma and space. |
| `argument` | One per input. Give a unique identifier in `name`, a human-readable type label in `type` and a description as text. |
| `returns` | Required description of the output, including type-dependent behaviour when relevant. |
| `remarks` | Optional notes about boundaries, rounding, culture or null handling. |
| `example` | At least one. Put a complete, reproducible formula inside a single `code` child followed by one `expected` child. The Pages build runs it with default options and invariant culture. |
| `seealso` | Optional, repeatable. Use a C# implementation type in `cref`. The generator preserves the reference as written. |

Use `<argument>` for expression-language inputs. The C# evaluation methods receive an array, so C# method parameter tags would describe a different contract.

- Zero arguments use `PI()` and no argument elements.
- Optional inputs follow required inputs. Use `optional="true"` on the final argument of `Date(value, [format])`.
- A repeatable input comes last. Use `repeatable="true"` on the value argument of `Sum(value, ...)`.
- Text and formulas must be valid XML. Write `&amp;` for an ampersand and `&lt;` for a less-than sign.

## Operators

Follow the same schema. Separate operands and the primary operator symbol with spaces. Use `left * right` for a binary operator, `! value` for a prefix operator and a single literal token for a grouping delimiter. Declare each named operand once in syntax order. Use remarks and additional examples for alternate forms such as unary minus. The runtime registry remains the authority for aliases and precedence.

For example, document both the symbolic and word forms of logical AND. Escape XML characters in the syntax and code blocks. Keep each example self-contained and append extra examples after existing ones to preserve playground links.

```xml
/// <summary>Combines two conditions and stops at the first false value.</summary>
/// <syntax>left &amp;&amp; right</syntax>
/// <argument name="left" type="Boolean">The first condition to check.</argument>
/// <argument name="right" type="Boolean">The condition to check only when the first is true.</argument>
/// <returns>True when both conditions are true.</returns>
/// <example><code>true &amp;&amp; false</code><expected type="Boolean">False</expected></example>
/// <example><code>true and false</code><expected type="Boolean">False</expected></example>
/// <seealso cref="OrOperator"/>
```

The site generator checks that the documented symbol is registered for the operator. It reads precedence in both prefix and binary contexts. For grouping delimiters, omit operand tags and show a complete grouped expression in the examples.

## Build and validation

The [shared MSBuild import](../../Source/Expressive.Documentation.Generators/Documentation.targets) supplies function and operator sources as additional files to a Roslyn incremental generator. It emits an internal `Expressive.Documentation.BuiltInDocumentation.Entries` catalogue in the consuming project. The documentation tool, editor and generator tests import it. Both playgrounds use the editor catalogue for suggestions and parameter guidance. Consumers require no XML parser at runtime.

- **EXPDOC001** reports malformed XML, missing descriptions or examples, invalid argument declarations and signature mismatches.
- **EXPDOC002** reports duplicate implementation names.
- The compiler checks structure. The Pages build evaluates every example and rejects an unexpected result or CLR type before rendering the reference.

Use the CLR type name, such as `Int32`, `Double` or `Decimal`. Write the result as displayed in the reference, using invariant culture. Use `True` or `False` for booleans, JSON quotes for strings (including `""` for an empty string), `yyyy-MM-dd HH:mm:ss.fff` for dates and `<expected type="null">null</expected>` for null. Escape XML characters in text. Double results may differ by up to two representable steps to accommodate platform math libraries. Review any changed expectation against the intended behaviour before updating it.

From the repository root, run

```sh
dotnet test Source/Expressive.Documentation.Generators.Tests -c Release -p:GeneratePackageOnBuild=false
dotnet run --project Documentation/Generator -c Release -p:GeneratePackageOnBuild=false -- /tmp/expressive-reference.json
```
