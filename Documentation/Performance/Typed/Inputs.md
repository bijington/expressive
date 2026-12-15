# Typed inputs and results

Use a dictionary when the set of names is determined at runtime. The dictionary controls case sensitivity.

```csharp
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

Supported scalar inputs are bool, int, long, double, decimal and string. Use default(ExpressiveValue) for null. For a result whose type can vary, use Expression<ExpressiveValue>, check IsNull and call Get<T>() with the actual result type. A mismatched numeric type fails a cast.

The allocation test updates a dictionary and evaluates the cached expression on each of 1,000 iterations after warm-up. Construction, concurrent calls, legacy extension callbacks and non-scalar results can allocate. The original Expression API remains available.
