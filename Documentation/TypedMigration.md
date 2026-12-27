# Choosing an evaluation API

This guide covers the development branch. The typed expression classes are unavailable in ExpressiveParser 3.0.1. Existing callers can keep using their current API.

| What your application needs | Suggested entry point |
| --- | --- |
| Existing object inputs and a known result type | `Expression.Evaluate<TResult>(inputs)` |
| Scalar inputs by name and a known result type | `Expression<TResult>.Evaluate(values)` |
| A model that resolves scalar variables directly | `Expression<TModel, TResult>.Evaluate(model)` with `IExpressiveModel` |
| A nullable or varying scalar result | `Expression<ExpressiveValue>` when the caller knows how to interpret each result |
| Collections, nested expressions, an existing `IVariableProvider` or callback-based `EvaluateAsync` | Keep `Expression` |

## Move one formula at a time

Start with an existing object dictionary. A generic method gives you a typed result while the dictionary still boxes value types.

```csharp
using Expressive;
using Expressive.Typed;
using System.Collections.Generic;

const string formula = "[Price] * [Quantity]";
var inputs = new Dictionary<string, object> { ["Price"] = 10m, ["Quantity"] = 3 };
var original = new Expression(formula);
decimal total = original.Evaluate<decimal>(inputs);
```

Change the dictionary value type and move the result type to the expression. Both examples return 30m.

```csharp
var values = new Dictionary<string, ExpressiveValue> { ["Price"] = 10m, ["Quantity"] = 3 };
var typed = new Expression<decimal>(formula);
decimal typedTotal = typed.Evaluate(values);
```

Reuse the expression across evaluations. For reflection-free model access, implement `IExpressiveModel.TryGetValue` or see the [optional source generator](../Source/Expressive.Generators/README.md). Test your own extensions when publishing with Native AOT.

## Check the boundaries

- **Names.** With object dictionaries, `IgnoreCaseForParsing` allows `[price]` to match `Price`. Typed dictionaries use their own comparer. Pass `StringComparer.OrdinalIgnoreCase` to the dictionary constructor for case-insensitive names. A model receives the name without brackets and controls matching itself.
- **Values.** Supported scalar types are `bool`, `int`, `long`, `decimal`, `double`, `DateTime` and `string`. For a present null, return true from the model with `default(ExpressiveValue)`. Return false for a missing variable. Reading a missing variable raises `ExpressiveException`. An unselected branch of `If` can leave it unread.
- **Results.** Choose the actual result type. For example, `5/2` returns a double. Asking for an int causes an `ExpressiveException` wrapping an `InvalidCastException`. Both typed wrappers expose `ReferencedVariables` before evaluation, including unselected branches. Use `value.TryGet(out decimal amount)` to probe an exact scalar type. Null and mismatches return false and set the output to default. Check `IsNull` before calling `Get<T>()` on an `ExpressiveValue`. A mismatched cast there throws directly. Returning `object` can reintroduce boxing.
- **Extensions.** Register functions and operators on a shared `Context` before evaluation and pass it to the constructor. When an object callback receives typed inputs, use `TryGetValue`. The adapter does not support indexing, enumeration or mutation. Keep object inputs for callbacks requiring those operations. See [typed extensions](Performance/Typed/Extensions.md) and [input benchmarks](Performance/Typed/Inputs.md).
- **LINQ expression trees.** Importing both `Expressive.Typed` and `System.Linq.Expressions` makes unqualified `Expression<T>` ambiguous. Alias the LINQ namespace with `using Linq = System.Linq.Expressions;` and write `Linq.Expression<Func<int, int>>` for a tree.

See the [public API review](PublicApiReview.md) for compatibility evidence and open decisions.

## Sharing compiled expressions

Finish configuring the context before sharing an expression. Initial compilation publishes the expression tree and variable names together. Cached evaluation uses each call's inputs. Give each caller its own inputs or use read-only data. Avoid concurrent changes to registrations. A DI scope must remain alive while any expression using its services is running.

Use stateless typed functions, operators and callbacks for parallel work. Legacy `IFunction` exposes a mutable `Variables` property. Expressive serializes calls on the same instance and restores its prior variables when the call ends. If a nested legacy call would block on another thread, it fails with an exception to avoid deadlock. Avoid waiting for another evaluation inside such a callback. Use independent instances for concurrent workflows with interdependent callbacks.

`#Now#` and `#Today#` read the local clock when the token is evaluated, including in cached expressions. For a fixed timestamp throughout a calculation, pass a DateTime variable instead.

## Detect integer overflow

Set `ExpressiveOptions.CheckedArithmetic` on an expression or context to check integer addition, subtraction, negation, multiplication and the sums used by `Sum`, `Mean` and `Average`. The check applies to the intermediate result type. The default and the existing `All` flag retain their previous behaviour. Floating-point operations and user callbacks keep their own arithmetic rules.

```csharp
var options = ExpressiveOptions.CheckedArithmetic;
var total = new Expressive.Typed.Expression<long>("Long(123456) * 789456", options);
var result = total.Evaluate(); // 97463079936
```

Without `Long`, the two Int32 operands overflow before the result is converted. With checking enabled, evaluation throws an `ExpressiveException` whose base exception is an `OverflowException`. Widen an operand before the calculation when a larger result is intended.
