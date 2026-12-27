# Typed functions and operators

Register callbacks on a shared context before compiling your expressions. This example defines a lazy choice and uses `**` to multiply a decimal price by an integer quantity.

```csharp
using Expressive;
using Expressive.Operators;
using Expressive.Typed;
using System.Collections.Generic;

var context = new Context(ExpressiveOptions.None);
context.RegisterTypedFunction("Choose", args =>
{
    args.RequireCount(3);
    return args.Evaluate(args.Evaluate<bool>(0) ? 1 : 2);
});
context.RegisterTypedOperator("**", OperatorPrecedence.Multiply,
    args => args.Evaluate<decimal>(0) * args.Evaluate<int>(1));

var total = new Expression<decimal>(
    "Choose(true, [Price] ** [Quantity], [Missing])", context);
var result = total.Evaluate(new Dictionary<string, ExpressiveValue>
{
    ["Price"] = 10m,
    ["Quantity"] = 4
}); // 40m
```

Only the selected branch runs, so the missing variable is never read. The same context works with `Expression<TModel, TResult>` and generated models.

- `ExpressionArguments` is stack-only and valid for the duration of the callback. Each call to `Evaluate(index)` evaluates that argument again. Save the result locally to reuse it.
- `Evaluate<T>(index)` expects the exact type. Use `Evaluate(index)` to forward an `ExpressiveValue` unchanged.
- `TryGetVariable(name, out value)` takes a name without brackets and returns true for a supplied null.
- Operators default to binary infix. Pass `operandCount: 1` for a unary prefix operator.
- For reusable implementations, register an `ITypedFunction` or `ITypedOperator` instance. Recreate cached expressions after replacing a registration.

The existing object-based extension APIs remain available. Calling those extensions can still box scalar values. Typed callbacks can keep scalar arguments and results unboxed throughout cached evaluation. Parsing, registration and allocations inside your own callback are separate costs.
