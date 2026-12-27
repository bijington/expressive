# Expressive

Expressive is a cross-platform expression parsing and evaluation framework. The package includes assemblies for .NET Standard 2.0 and .NET 10. The .NET 10 assembly is analysed for trimming and Native AOT compatibility.

For Native AOT, use typed dictionaries or implement `IExpressiveModel` to resolve variables without reflection. Publish and test your application with its custom functions and operators to check the compatibility of those extensions.

Explore the [language reference](https://bijington.github.io/expressive/docs/). To register scoped functions and operators, use the matching version of [ExpressiveParser.DependencyInjection](https://bijington.github.io/expressive/docs/dependency-injection.html).

See [Choosing an evaluation API](https://github.com/bijington/expressive/blob/main/Documentation/TypedMigration.md) for migration examples and compatibility notes.

## Usage Example

```csharp
var expression = new Expression("1+2");
var result = expression.Evaluate();
```

For further detail of usage please see the ([Usage wiki page](https://github.com/bijington/expressive/wiki/Usage))