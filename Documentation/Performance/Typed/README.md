# Typed evaluation in Expressive

Run `sh Documentation/Performance/Typed/integrated.sh` from the repository root with Git, tar and the .NET 11 SDK. The script compares source at 81b2b93 with the working tree. Both are compiled into the benchmark program in Release mode with tiered compilation. The printed temporary directory is retained for inspection.

## Built-in allocation audit

All 35 remaining object-based built-ins now evaluate typed arguments and results. These include 19 date functions, 10 string functions, four statistics functions and the Date and String conversions. Typed dictionaries and generated models accept DateTime values.

[Allocation tests](../../../Source/Expressive.Tests/BuiltInAllocationTests.cs) compare cached evaluation with the same test run at cb73aa1. Each row shows managed bytes per evaluation on the calling thread, averaged over 1,000 iterations after warm-up. The local Release test project targets net6.0 and ran with major roll-forward to .NET 8 on Arm64. Inputs were n = 2 and s = "abc". Parsing, first-use setup and input construction are excluded.

| Expression | Before (B) | After (B) |
|---|---:|---:|
| `Contains([s], 'b')` | 72 | 0 |
| `StartsWith([s], 'a')` | 72 | 0 |
| `EndsWith([s], 'c')` | 72 | 0 |
| `Length([s]) + IndexOf([s], 'b', [n] - 2)` | 120 | 0 |
| `YearOf(AddDays(#2020-01-01#, [n] + 1))` | 120 | 0 |
| `HoursBetween(#2020-01-01#, AddHours(#2020-01-01#, [n]))` | 120 | 0 |
| `Mean([n], [n] + 1, 7)` | 240 | 0 |
| `Average([n], 4, 6)` | 240 | 0 |
| `Median([n], 4, 6)` | 808 | 0 |
| `Mode([n], 4, [n])` | 1,200 | 0 |
| `Abs(-[n]) + Sum([n], 4)` | 0 | 0 |
| `([n] * 2 + 1) > 3` | 0 | 0 |

The tests enforce zero bytes for 24 warmed cases. Run them with `dotnet test Source/Expressive.Tests -c Release --filter FullyQualifiedName~BuiltInAllocationTests` on a .NET Core target.

Median and Mode each retain up to four cleared buffers per thread for nested calls. Larger inputs (list capacity or distinct key count above 256) and deeper nesting can require fresh storage. Regex reuses the last pattern for the same culture on each function instance. Returning new strings, changing regex patterns and enumerating collections can allocate. Legacy object APIs, custom formatters and fallback conversions between dissimilar types can still box values.

## Integrated results

[Full measurements](integrated.txt) on .NET 11.0.1 Arm64. The harness reuses cached expressions and a dictionary with preboxed inputs. It times seven batches after warm-up and reports the median and current-thread managed allocations. Setup, parsing, input updates and first-use generic initialisation are excluded.

| Cached call | Baseline ns | Typed ns | Baseline bytes | Typed bytes |
|---|---:|---:|---:|---:|
| Integer literal | 5.5 | 8.3 | 0 | 0 |
| Integer arithmetic with variables | 102.9 | 81.0 | 264 | 0 |
| 32 integer terms | 1108.2 | 805.4 | 2728 | 0 |
| Long | 108.1 | 68.6 | 176 | 0 |
| Decimal | 117.3 | 84.5 | 192 | 0 |
| Double | 124.7 | 73.3 | 200 | 0 |
| Boolean | 114.4 | 83.9 | 248 | 0 |
| If and Abs | 84.1 | 77.4 | 136 | 0 |
| Integer arithmetic returned as object | 111.7 | 85.2 | 264 | 24 |

The literal case regressed by 2.8 ns. Timings vary by runtime and workload. The allocation regression tests also exercise the library via the test project's project reference.

## How to use it

Use `expression.Evaluate<int>(variables)` or the matching result type. Generic evaluation retains cast semantics, so use `Evaluate<double>()` for integral division. Variables can change type between calls. The evaluator carries int, long, decimal, double and bool in a tagged struct through built-in operators, numeric conversions, mathematical functions, logical functions and Min/Max. A cached reader extracts the requested scalar type directly.

The public object API still needs a box for computed value-type results. Input dictionaries and providers still accept objects. Custom functions, non-typed built-ins, collections, other scalar types and fallback conversions can still box. Provider adapters, comparer changes and uncached parsing can allocate independently.

## Original integer prototype

The following experiment uses the historical source at 81b2b93. Its measurements describe the earlier integer-only design.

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

## Prototype recommendation

Keep the scalar list fix independent. For repeated integer arithmetic, consider selecting a typed implementation at compile time for supported root nodes. This could avoid extra dispatch on literals and keep operator semantics near the existing implementations. The prototype still uses object dictionaries, function boundaries and a generic cast whose boxing elimination depends on the JIT.

The harness compares values or innermost exception types against the object API, including changing types, overflow, null, arrays, missing variables, division and a side-effecting operand. Before integration, test full exception wrapping, custom operators, providers, collection behaviour, NoCache, short-circuiting and supported runtimes. The prototype is intentionally isolated from shipping code.
