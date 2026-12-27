# Typed evaluation validation

Measured commit `9bf7954` on Apple M1, macOS arm64, .NET 10.0.3 and 11.0.1 with the [CI benchmark commands](../../../Source/Expressive.Benchmarks/README.md). BenchmarkDotNet used one launch, three warmups and three measured iterations targeting 100 ms each. Timings are short-run medians on one machine. All 22 cases passed their allocation budgets.

| Workload | .NET 10 ns | .NET 11 ns | .NET 10 B/op | .NET 11 B/op | Budget B/op |
|---|---:|---:|---:|---:|---:|
| TokeniseShort | 1,119.1 | 1,103.2 | 408 | 408 | 480 |
| TokeniseChain | 7,038.5 | 7,047.1 | 3928 | 3928 | 4352 |
| CompileShort | 1,426.7 | 1,388.8 | 912 | 912 | 1024 |
| CompileChain | 10,985.6 | 10,635.9 | 9536 | 9536 | 10752 |
| Construct | 28.8 | 25.9 | 184 | 184 | 208 |
| FirstSharedContext | 3,472.6 | 3,357.6 | 2416 | 2416 | 2752 |
| FirstFreshContext | 8,845.8 | 8,442.4 | 23320 | 22776 | 26624 |
| CachedDictionary | 113.6 | 99.4 | 0 | 0 | 0 |
| CachedModel | 82.5 | 81.5 | 0 | 0 | 0 |
| CachedExtension | 63.0 | 56.5 | 0 | 0 | 0 |
| CachedObject | 150.8 | 133.3 | 32 | 32 | 32 |

## Interpretation

For the same discounted order, the cached model and dictionary paths avoid the boxed decimal result observed with the object API. The typed extension uses a separate formula. These results cover warmed scalar paths only. Building inputs, producing strings, invoking object extensions or using other formulas can allocate.

The first evaluation with a new context allocates over nine times as much as the first evaluation with a shared context. Reuse expressions when only inputs change. For applications parsing many distinct formulas, profile context initialisation and token storage first. Compilation includes tokenisation, so the two rows overlap.

## Regression checks

The allocation test suite includes 1,000 cached evaluations with both a failed long probe and a successful int probe per iteration. It measured zero managed bytes on .NET 8, 10 and 11. The [headless playground](../../../Source/Expressive.Playground/README.md) passed `--verify` after both full trimming and Native AOT publishing on .NET 10 for `osx-arm64`. The native build roots the library for analysis. These runs cover the shared evaluation code, including the editor and generated bindings. The MAUI UI has separate platform dependencies.
