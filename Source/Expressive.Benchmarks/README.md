# Expressive benchmarks

Run from `Source/Expressive.Benchmarks` with the .NET 11 SDK, the .NET 10 and 11 runtimes and Python 3. The project is excluded from NuGet packaging. It pins BenchmarkDotNet 0.16.0-preview.2 because 0.15.8 cannot start a .NET 11 benchmark process.

## Reproduce the CI run

```sh
dotnet run -c Release -f net10.0 -- --filter '*' --job short --iterationTime 100 --exporters json --artifacts ./artifacts/net10
python3 compare.py ./artifacts/net10
```

Repeat with `net11.0` and a separate output directory. For a longer investigation, omit `--job short --iterationTime 100`. Use `--filter '*Cached*'` to focus on repeated evaluation. The comparison script requires the complete suite in each directory.

## What the measurements include

- **CreateContext** constructs a context with the default built-ins. **CreateContextWithCustomExtensions** also constructs and registers one `ITypedFunction` and one `ITypedOperator`. Both stop before parsing. Subtract their allocation counts to estimate the extra registration cost.
- **CompileManualContext** compiles `DoublePrice([Price]) ** [Quantity]` against a warmed, manually configured context. **CachedManualContext** evaluates the same expression with a reused typed dictionary. The function doubles a decimal price of 10 and the operator multiplies it by an integer quantity of 3. Setup checks that both paths produce 60. **CompileDIContext** and **CachedDIContext** use the same implementations, expression and inputs with a scoped context resolved during setup.
- **ResolveDIContext** creates and disposes a fresh scope and resolves the configured context. Building the root provider is a startup cost excluded from measurement. The scope stays alive for the separate compile and cached benchmarks.
- **Tokenise** scans `1 + 2 * 3` or 32 ones joined by plus signs. **Compile** includes tokenisation and expression tree construction. Both reuse a warmed context. Setup binds delegates to the internal methods using reflection once, outside measurement. The library needs no benchmark-specific API.
- **Construct** creates a typed expression with an existing context. Compilation is lazy. **FirstSharedContext** adds compilation and evaluation. **FirstFreshContext** also creates a context, registers built-ins and initialises keyword caches.
- **CachedDictionary**, **CachedModel** and **CachedObject** calculate the same discounted total with reused inputs. The model is a generated record struct. The object case uses preboxed inputs and returns a boxed decimal. **CachedExtension** calls a typed function with a decimal and an integer.
- Setup verifies results before measurement. The benchmarks run in separate processes and use BenchmarkDotNet's memory diagnoser.

## Interpreting a pull request

CI measures the PR base first and the proposed merge second on the same runner, using the candidate benchmark code for both. Each runtime gets its own job summary and downloadable reports. Pushes to main and manual runs check absolute limits without a base. For local comparison on the same machine and runtime, run `python3 compare.py ./artifacts/candidate --base ./artifacts/base`.

The [limits](compare.py) are managed bytes per operation. All cached typed cases have a zero-byte budget. The legacy decimal result allows 32 bytes. Other limits allow roughly 10–18% above initial measurements to accommodate runtime differences. Missing, duplicate or invalid measurements fail the check. Review any change to a limit alongside the measured difference and its cause.

CI fails if the DI path allocates more than the corresponding manual path during compilation or cached evaluation. Both cached paths must allocate zero bytes. The fresh scope may add up to 1,024 bytes over manual context creation with custom extensions. This allows headroom above the initial 800–832 bytes measured locally. The report compares DI and manual median times on the same run separately from changes against the PR base.

Median slowdowns above 25% are flagged for investigation. A short run on a shared runner is noisy. Repeat with a longer job before drawing conclusions about a timing change.

## Initial measurements

Local Release run against `090d23c` on Apple M1, SDK 11.0.101, using the short CI configuration. Times are median nanoseconds per operation. These are examples for comparison, not absolute timing targets.

| Case | .NET 10.0.3 ns | .NET 11.0.1 ns | .NET 10 B/op | .NET 11 B/op |
|---|---:|---:|---:|---:|
| TokeniseShort | 1,137.5 | 1,133.3 | 408 | 408 |
| TokeniseChain | 7,230.1 | 7,238.0 | 3,928 | 3,928 |
| CompileShort | 1,443.5 | 1,421.6 | 912 | 912 |
| CompileChain | 11,271.5 | 11,012.3 | 9,536 | 9,536 |
| Construct | 29.0 | 26.5 | 184 | 184 |
| FirstSharedContext | 3,525.8 | 3,465.5 | 2,416 | 2,416 |
| FirstFreshContext | 8,948.2 | 9,075.1 | 23,320 | 22,776 |
| CachedDictionary | 114.0 | 105.5 | 0 | 0 |
| CachedModel | 82.7 | 80.6 | 0 | 0 |
| CachedExtension | 58.4 | 56.7 | 0 | 0 |
| CachedObject | 151.5 | 142.4 | 32 | 32 |

## Manual registration baseline

Measured against `57d322e` on Apple M1 with SDK 11.0.101 using the short CI configuration. Compare future DI and manual cases on the same runner. The short runs give approximate median times.

| Case | .NET 10.0.3 ns | .NET 11.0.1 ns | .NET 10 B/op | .NET 11 B/op |
|---|---:|---:|---:|---:|
| CreateContext | 3,419.2 | 3,348.1 | 17,904 | 17,376 |
| CreateContextWithCustomExtensions | 3,537.0 | 3,474.0 | 18,352 | 17,768 |
| CompileManualContext | 1,289.7 | 1,265.8 | 1,224 | 1,224 |
| CachedManualContext | 71.8 | 71.8 | 0 | 0 |

Constructing and registering the two extensions added 448 B on .NET 10 and 392 B on .NET 11. CI caps this difference at 512 B independently of the overall context budgets. Cached evaluation must remain allocation-free.

## Context allocation changes

Local Release measurements on Apple M1, SDK 11.0.101, using the short CI configuration. The comparison uses the earlier DI validation run (`e102afc`) on the same machine. The intervening playground and packaging changes left the engine and benchmarks unchanged. These runs measure repeated construction after static initialisation.

| Case | .NET 10 B/op before → after | .NET 11 B/op before → after |
|---|---:|---:|
| CreateContext | 17,936 → 5,520 | 17,408 → 5,520 |
| CreateContextWithCustomExtensions | 18,352 → 5,840 | 17,800 → 5,792 |
| ResolveDIContext | 19,152 → 6,640 | 18,600 → 6,624 |
| FirstFreshContext | 23,320 → 9,824 | 22,776 → 9,816 |
| CachedManualContext and CachedDIContext | 0 → 0 | 0 → 0 |

The median for default construction fell from 3,391 to 1,531 ns on .NET 10 and from 3,409 to 1,471 ns on .NET 11. Timing varies between short runs. Contexts copy a lookup of stateless operators and initially share their sorted tags. Registering or removing an operator invalidates only the local keyword cache. Functions and their state stay local. Typed functions skip the legacy callback allocation and the initial dictionary capacity covers the built-ins.
