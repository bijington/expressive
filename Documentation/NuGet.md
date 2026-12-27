# Expressive

Expressive is a cross-platform expression parsing and evaluation framework. The package includes assemblies for .NET Standard 2.0 and .NET 10. The .NET 10 assembly is analysed for trimming and Native AOT compatibility.

For Native AOT, use typed dictionaries or implement `IExpressiveModel` to resolve variables without reflection. Publish and test your application with its custom functions and operators to check the compatibility of those extensions.

Explore the [language reference](https://bijington.github.io/expressive/docs/). To register scoped functions and operators, use the matching version of [ExpressiveParser.DependencyInjection](https://bijington.github.io/expressive/docs/dependency-injection.html).

See [Choosing an evaluation API](https://github.com/bijington/expressive/blob/main/Documentation/TypedMigration.md) for migration examples and compatibility notes.

## Evaluate a formula with typed inputs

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

[Try the browser playground](https://bijington.github.io/expressive/playground/) or [bind a C# model with the optional source generator](https://github.com/bijington/expressive/blob/main/Source/Expressive.Generators/README.md).
