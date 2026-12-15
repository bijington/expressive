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

Use a model when the names correspond to readable public instance properties.

```csharp
var total = new Expression<Order, decimal>("If([Discounted], [Price] * 0.9, [Price]) * [Quantity]");
decimal result = total.Evaluate(new Order(10m, 3, true));

public readonly record struct Order(decimal Price, int Quantity, bool Discounted);
```

The model constructor discovers properties by reflection and compiles getters for referenced names. Evaluation reads a property each time the selected branch references it. The getter lookup uses the expression's parsing comparer. Trimming and native AOT have not been validated.

Supported scalar inputs are bool, int, long, double, decimal and string. Use default(ExpressiveValue) for null. For a result whose type can vary, use Expression<ExpressiveValue>, check IsNull and call Get<T>() with the actual result type. A mismatched numeric type fails a cast.

The allocation test updates a dictionary and supplies a new struct model on each iteration. On .NET 8 the two warmed calls together allocated zero managed bytes across 1,000 iterations. Construction, concurrent calls, legacy extension callbacks and non-scalar results can allocate. The original Expression API remains available.
