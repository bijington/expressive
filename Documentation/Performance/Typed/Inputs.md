# Typed inputs and results

Use a dictionary when the set of names is determined at runtime. The dictionary controls case sensitivity.

```csharp
using Expressive;
using Expressive.Typed;
using System.Collections.Generic;

var values = new Dictionary<string, ExpressiveValue>
{
    ["Price"] = 10m,
    ["Discounted"] = true,
    ["Quantity"] = 3
};
var total = new Expression<decimal>("If([Discounted], [Price] * 0.9, [Price]) * [Quantity]");
decimal first = total.Evaluate(values); // 27
values["Quantity"] = 4;
decimal second = total.Evaluate(values); // 36
```

Supported scalar inputs are bool, int, long, double, decimal, DateTime and string. Use default(ExpressiveValue) for null. For a result whose type can vary, use Expression<ExpressiveValue>, use `TryGet<T>` for an exact scalar match or check `IsNull` before calling `Get<T>()`. A mismatched numeric type fails a cast.

The allocation test updates a dictionary and evaluates the cached expression on each of 1,000 iterations after warm-up. Construction, concurrent calls, legacy extension callbacks and non-scalar results can allocate. The original Expression API remains available.

## Model inputs

The [optional source generator](../../../Source/Expressive.Generators/README.md) creates lookups for partial models marked with `[ExpressiveModel]`. To implement lookups manually, omit the attribute and use the following pattern.

A model implements `IExpressiveModel` and controls which names it exposes. A lookup receives the original name without brackets. Return false for a missing variable, or true with a default value for an explicit null.

```csharp
var total = new Expression<Order, decimal>("[Price] * [Quantity]");
decimal result = total.Evaluate(new Order(10m, 3));

public readonly record struct Order(decimal Price, int Quantity) : IExpressiveModel
{
    public bool TryGetValue(string name, out ExpressiveValue value)
    {
        switch (name)
        {
            case nameof(Price): value = Price; return true;
            case nameof(Quantity): value = Quantity; return true;
            default: value = default; return false;
        }
    }
}
```

Use the concrete model type as the generic argument to keep struct inputs unboxed. The evaluator calls the model directly and only reads values on branches it evaluates. Model lookup defines case sensitivity, independently of how the parser recognises operators and functions. No reflected property discovery or runtime code generation is required.

See [Typed functions and operators](Extensions.md) for custom callbacks with dictionary or model inputs.
