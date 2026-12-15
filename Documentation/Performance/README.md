# Expressive performance measurements

For ongoing pull request checks, see the [BenchmarkDotNet suite](../../Source/Expressive.Benchmarks/README.md) for .NET 10 and .NET 11.

## Parsing and tokenisation

Run `sh Documentation/Performance/parsing.sh` from the repository root with Git and the .NET 11 SDK. It compiles the same [harness](Program.cs) against merged main at `a2477fe` and the working source in separate temporary directories. The older experiments below use a different baseline.

These results are from .NET 11.0.1 on Arm64, Release, with tiered compilation disabled. Times are medians of seven warmed batches. Allocations are managed bytes on the calling thread per operation. The harness compiles the source directly so it can access the internal scanner and parser. Timings vary by machine and runtime.

| Operation | Before (µs) | After (µs) | Before (B) | After (B) |
|---|---:|---:|---:|---:|
| Scan `1+2*3` | 56.69 | 0.64 | 23,776 | 408 |
| Scan `1 + 2 * 3` | 105.64 | 1.41 | 48,600 | 408 |
| Compile `1+2*3` | 58.97 | 1.12 | 24,656 | 912 |
| Compile `Abs([x] - 5) + 2` | 138.80 | 2.59 | 64,432 | 1,392 |
| Compile 32 ones joined by `+` | 752.10 | 13.43 | 365,560 | 9,536 |
| Construct and evaluate `1+2*3`, shared context | 58.87 | 1.21 | 25,464 | 1,056 |
| Construct and evaluate `1+2*3`, fresh context | 62.92 | 16.38 | 42,904 | 21,440 |

Compilation includes tokenisation. The first six rows reuse a context with sorted names already cached. The final row includes registering built-ins and sorting names on every call. Cached evaluation bypasses the parser, so these improvements apply when compiling new expressions.

Each context caches function and operator names separately, longest first. Registration and removal invalidate the affected cache. Indexed ordinal comparisons avoid allocating candidate substrings and work on .NET Standard 2.0 without adding a span dependency. Operators retain their existing token queue API. The built-in addition, subtraction and grouping operators no longer copy the remaining queue to check whether they can capture a token.

## Original experiments

Run `sh Documentation/Performance/run.sh` with Python 3 and the .NET 11 SDK. The script prints the temporary directory it leaves for inspection. It compiles the library source with the harness in Release mode so internal stages are accessible. See [results](results.txt) for the run on Arm64, .NET 11.0.1, revision 81b2b93. These figures depend on runtime, compiler and workload. The packaged target frameworks were not measured.

Each row reports the median time of seven warmed batches and the corresponding managed bytes per operation on the current thread. Tiered compilation was disabled. Small timing differences can reflect noise. Scan and compile reuse a parser. Compile includes scanning. First evaluation constructs an expression each time. Cached evaluation reuses its compiled tree. Inputs and expected values are in [Program.cs](Program.cs).

## Findings in order of impact

1. Context.FunctionNames and OperatorNames use deferred sorting. KeywordTokenExtractor enumerates these at each position and allocates a substring for each candidate. For 1+2*3, sorting once per extractor reduced scanning from 57.2 to 7.1 µs. Comparing in place brought it to 3.8 µs and cut allocations from 23,776 to 1,312 bytes. Four spaces nearly doubled baseline scan time because whitespace reaches the extractors. Consider skipping whitespace early if custom names allow it. Cache ordered names in Context with invalidation on registration and removal. The experimental snapshot misses later changes and charges sorting to each new parser.
2. PlusOperator and SubtractOperator copy the remaining queue for a check that currently always succeeds in OperatorBase. Repeating this across a chain copies a quadratic number of references. Removing those checks after the other experiments lowered compile allocations for 32 terms from 39,952 to 20,856 bytes, with identical scan allocations. Verify unary signs and invalid expressions before shipping.
3. BinaryExpressionBase.EvaluateAggregates creates two lists before the scalar return. Deferring both saved 64 bytes per cached integer addition. The remaining 24 bytes match the boxed result from Numbers.Add with preboxed operands. Unboxing alone allocated zero. Evaluate<int> casts the object result and retained the same allocations. Consider typed arithmetic only if cached evaluation still dominates after deferring lists.
4. Reuse compiled expressions when possible. Constructing a default Context alone allocated 16,160 bytes. Shared contexts must have compatible options and registrations.

Experiments are cumulative. Indexed comparisons affect scanning and deferred lists affect evaluation. The harness checks token text reconstruction and numeric results for four examples only. It does not establish compatibility for dynamic registration, culture, error paths, collections or custom operators.
