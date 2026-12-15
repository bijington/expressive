# Expressive model generator

The optional `ExpressiveParser.Generators` analyser generates an explicit implementation of `Expressive.IExpressiveModel` in the assembly that declares the model. The generator runs at compile time. It uses no runtime reflection, expression compilation or property dictionaries.

Reference the analyser alongside a version of ExpressiveParser that provides `IExpressiveModel` and `ExpressiveValue`. The build needs Roslyn 4.8 or newer. Use `PrivateAssets="all"` on the generator package reference. For releases containing the generator, set `ExpressiveVersion` to the same published version for both packages.

```xml
<ItemGroup>
  <PackageReference Include="ExpressiveParser" Version="$(ExpressiveVersion)" />
  <PackageReference Include="ExpressiveParser.Generators" Version="$(ExpressiveVersion)" PrivateAssets="all" />
</ItemGroup>
```

Run `bash eng/check-packages.sh` at the repository root to build and test both packages in an isolated local feed.

When building from source, add these references with paths relative to your project.

```xml
<ItemGroup>
  <ProjectReference Include="../Expressive/Expressive.csproj" />
  <ProjectReference Include="../Expressive.Generators/Expressive.Generators.csproj"
                    OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
</ItemGroup>
```

## Example

```csharp
using Expressive;
using Expressive.Typed;

var total = new Expression<Order, decimal>(
    "If([Discounted], [Price] * 0.9, [Price]) * [Quantity]");
decimal result = total.Evaluate(new Order(10m, 3, true)); // 27

[ExpressiveModel]
public readonly partial record struct Order(
    [property: ExpressiveName("Price")] decimal UnitPrice,
    int Quantity,
    bool Discounted)
{
    [ExpressiveIgnore]
    public System.DateTime Created => System.DateTime.UtcNow;
}
```

The generator supplies the attributes in the consumer assembly. Use `[ExpressiveName("...")]` directly on a property or the `property:` target on positional record parameters. An alias replaces the original name. Lookups use exact, case-sensitive names. A missing variable and a property containing null remain distinct.

Only public readable instance properties declared on the model are mapped. Fields, inherited properties, indexers, static properties and non-public getters are excluded. Each lookup reads the selected getter once. Apply `[ExpressiveIgnore]` to exclude a property, including sensitive or unsupported values. Supported types are bool, int, long, double, decimal, DateTime, string, ExpressiveValue and their nullable forms.

The model and its containing classes or structs must be partial. Use the concrete model type in `Expression<TModel, TResult>` to avoid boxing structs. Manual implementations work without the analyser and can define custom matching rules.

## Compile-time errors

| ID | Resolution |
| --- | --- |
| EXP001 | Use a partial class, struct or record and make any containing types partial. Static, ref-like and file-local models are unsupported. |
| EXP002 | Choose a supported scalar or exclude the property. |
| EXP003 | Give each variable a unique name. |
| EXP004 | Supply a nonblank name without square brackets. |
| EXP005 | Choose manual implementation or generation for the model. |
