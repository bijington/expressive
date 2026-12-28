Expressive now lets you pass typed inputs to a formula and read the result directly as a C# value. You can adopt the new API one formula at a time. Existing `Expression`, object dictionaries, variable providers and callbacks remain supported.

[Try the browser playground](https://bijington.github.io/expressive/playground/) · [Browse the language reference](https://bijington.github.io/expressive/docs/) · [Read the migration guide](https://github.com/bijington/expressive/blob/main/Documentation/TypedMigration.md)

## Write a formula once and reuse it

With the preview of `ExpressiveParser` installed, import `Expressive.Typed` and choose the result type. This example calculates the price of an order with and without a 10% discount.

```csharp
using Expressive;
using Expressive.Typed;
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
```

The first evaluation compiles the formula. Later calls reuse it with fresh inputs. You can inspect `ReferencedVariables` before evaluation to find out which inputs a formula mentions.

## Bind models and extend the language

- **C# models.** Use `Expression<TModel, TResult>` with an `IExpressiveModel` implementation. The optional [ExpressiveParser.Generators](https://github.com/bijington/expressive/blob/main/Source/Expressive.Generators/README.md) package generates reflection-free variable lookups for models marked with `[ExpressiveModel]`.
- **Custom functions and operators.** Register typed extensions on a shared `Context`. The optional [ExpressiveParser.DependencyInjection](https://github.com/bijington/expressive/blob/main/Source/Expressive.DependencyInjection/README.md) package resolves extensions and their dependencies from the current service scope.

Use the same preview version for the core package and any companion packages. The core targets .NET Standard 2.0 and .NET 10. For Native AOT, use typed dictionaries or reflection-free models and test your custom extensions in a published build.

## Performance

The parser now avoids repeated queue copies and allocates less during tokenisation. Typed evaluation also avoids boxing supported scalar inputs and results. For the discounted order above, both typed paths measured **0 bytes of managed allocation per cached evaluation**.

| Cached evaluation | .NET 10 median | .NET 11 median | Allocated per call |
|---|---:|---:|---:|
| Generated model | 82.5 ns | 81.5 ns | 0 B |
| Typed dictionary | 113.6 ns | 99.4 ns | 0 B |
| Object API | 150.8 ns | 133.3 ns | 32 B |

These [short BenchmarkDotNet runs](https://github.com/bijington/expressive/blob/main/Documentation/Performance/Typed/Validation.md) used an Apple M1 on macOS at commit `9bf7954`. They exclude input setup and compilation. Other formulas, string results and extensions can allocate.

## Explore and debug formulas

The browser and MAUI playgrounds support editable variables, syntax highlighting, completion suggestions, function signatures and inline diagnostics. The searchable reference covers 66 functions and 22 operators. Open an example in the playground to change the inputs and see how the result changes.

## Fixes and upgrade notes

- Cached expressions now isolate inputs across concurrent evaluations. Finish configuring the context before sharing an expression and give each caller its own inputs. (#59)
- Escaped brackets in variable names now resolve consistently in the parser and editor. (#104)
- Mixed numeric comparisons preserve fractional values when comparing floats with integers. (#107)
- Subtraction, multiplication, division and remainder now handle a right-hand `byte` operand. (#194)
- Incomplete unary expressions report the missing operand. Chained unary operators are supported. (#137)
- Enable `ExpressiveOptions.CheckedArithmetic` to detect integer overflow. The default behaviour is unchanged. (#125)
- Registered function and operator lists now include built-ins. Check any menus populated from those lists for duplicates.

**Trying the preview?** We'd especially like feedback on migrating existing formulas, custom extensions and Native AOT deployments. [Open an issue](https://github.com/bijington/expressive/issues/new) with a small example, the expected result and your .NET version.
