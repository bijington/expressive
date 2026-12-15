# Strongly typed integer evaluation

Run from the repository root with Python 3 and .NET 11 installed.

```sh
sh Documentation/Performance/Typed/run.sh
DOTNET_TieredCompilation=1 sh Documentation/Performance/Typed/run.sh
```

The script builds three Release variants in a temporary copy of the library at the printed path. It leaves that directory available for inspection. The baseline uses the existing generic API. The second variant moves both aggregate lists below the scalar return. The third also adds [IntegerEvaluation.cs](IntegerEvaluation.cs) and routes dictionary-based Evaluate<int> through it. Compare the last two to isolate the extra benefit of typed arithmetic.

## Design

The generic API currently casts an object after evaluating the entire tree. Instead, the prototype carries an integer or a dynamic result in a readonly struct. It specialises addition, subtraction and multiplication when both operands are Int32. The original variable lookup still runs on each call, so a change of runtime type does not invalidate a cached assumption. Other nodes retain their own evaluation order and semantics, including division returning double. A dynamically typed right operand already evaluated by the prototype is passed back via a constant node to avoid executing it twice. That fallback can allocate.

## Measurements

[Results without tiering](results.txt) on .NET 11.0.1 Arm64, revision 81b2b93. Each cell gives median ns per call and allocated bytes per call over seven warmed batches. All expressions are cached and reuse a dictionary with preboxed values. Parsing, dictionary creation and updates are excluded.

| Expression | Baseline | Lists deferred | Typed plus deferred |
|---|---:|---:|---:|
| 1234 | 12.5 / 0 | 12.5 / 0 | 18.4 / 0 |
| 1234+2345 | 84.2 / 88 | 82.5 / 24 | 32.2 / 0 |
| [x]*[y]+[x]-7 | 330.3 / 264 | 329.7 / 72 | 248.8 / 0 |
| Abs([x])+1 | 190.1 / 112 | 193.0 / 48 | 155.5 / 24 |
| 32 copies of [x] added | 3253.5 / 2728 | 3192.9 / 744 | 2116.1 / 0 |

[Tiered run](tiered.txt) adds 700 ms of warm-up per case. Timing depends on JIT behaviour. The test compiles sources into the harness assembly and does not measure the published target frameworks.

## Recommendation

Keep the scalar list fix independent. For repeated integer arithmetic, consider selecting a typed implementation at compile time for supported root nodes. This could avoid extra dispatch on literals and keep operator semantics near the existing implementations. The prototype still uses object dictionaries, function boundaries and a generic cast whose boxing elimination depends on the JIT.

The harness compares values or innermost exception types against the object API, including changing types, overflow, null, arrays, missing variables, division and a side-effecting operand. Before integration, test full exception wrapping, custom operators, providers, collection behaviour, NoCache, short-circuiting and supported runtimes. The prototype is intentionally isolated from shipping code.
