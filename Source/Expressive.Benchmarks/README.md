# Expressive benchmarks

Run from `Source/Expressive.Benchmarks` with the .NET 11 SDK, the .NET 10 and 11 runtimes and Python 3. The project is excluded from NuGet packaging. It pins BenchmarkDotNet 0.16.0-preview.2 because 0.15.8 cannot start a .NET 11 benchmark process.

## Reproduce the CI run

```sh
dotnet run -c Release -f net10.0 -- --filter '*' --job short --iterationTime 100 --exporters json --artifacts ./artifacts/net10
python3 compare.py ./artifacts/net10
```

Repeat with `net11.0` and a separate output directory. For a longer investigation, omit `--job short --iterationTime 100`. Use `--filter '*Cached*'` to focus on repeated evaluation. The comparison script requires the complete suite in each directory.

## What the measurements include

- **Tokenise** scans `1 + 2 * 3` or 32 ones joined by plus signs. **Compile** includes tokenisation and expression tree construction. Both reuse a warmed context. Setup binds delegates to the internal methods using reflection once, outside measurement. The library needs no benchmark-specific API.
- **Construct** creates a typed expression with an existing context. Compilation is lazy. **FirstSharedContext** adds compilation and evaluation. **FirstFreshContext** also creates a context, registers built-ins and initialises keyword caches.
- **CachedDictionary**, **CachedModel** and **CachedObject** calculate the same discounted total with reused inputs. The model is a generated record struct. The object case uses preboxed inputs and returns a boxed decimal. **CachedExtension** calls a typed function with a decimal and an integer.
- Setup verifies results before measurement. The benchmarks run in separate processes and use BenchmarkDotNet's memory diagnoser.

## Interpreting a pull request

CI measures the PR base first and the proposed merge second on the same runner, using the candidate benchmark code for both. Each runtime gets its own job summary and downloadable reports. Pushes to main and manual runs check absolute limits without a base. For local comparison on the same machine and runtime, run `python3 compare.py ./artifacts/candidate --base ./artifacts/base`.

The [limits](compare.py) are managed bytes per operation. The three cached typed cases have a zero-byte budget. The legacy decimal result allows 32 bytes. Other limits allow roughly 10–18% above initial measurements to accommodate runtime differences. Missing, duplicate or invalid measurements fail the check. Review any change to a limit alongside the measured difference and its cause.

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
