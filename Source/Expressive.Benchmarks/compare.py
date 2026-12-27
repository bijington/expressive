"""Check BenchmarkDotNet allocation budgets and report same-runner timing changes."""

import argparse
import json
import math
from pathlib import Path

# Managed bytes per operation. Allow modest runtime variation outside the cached typed paths.
LIMITS = {
    "CreateContext": 20000,
    "CreateContextWithCustomExtensions": 20512,
    "CompileManualContext": 1408,
    "CachedManualContext": 0,
    "ResolveDIContext": 21536,
    "CompileDIContext": 1408,
    "CachedDIContext": 0,
    "TokeniseShort": 480,
    "TokeniseChain": 4352,
    "CompileShort": 1024,
    "CompileChain": 10752,
    "Construct": 208,
    "FirstSharedContext": 2752,
    "FirstFreshContext": 26624,
    "CachedDictionary": 0,
    "CachedModel": 0,
    "CachedExtension": 0,
    "CachedObject": 32,
}


def read_results(directory):
    paths = list((directory / "results").glob("*-report-full-compressed.json"))
    if len(paths) != 1:
        raise ValueError(f"Expected one JSON report under {directory}, found {len(paths)}")
    rows = {}
    for case in json.loads(paths[0].read_text(encoding="utf-8-sig"))["Benchmarks"]:
        name = case["Method"]
        median = case["Statistics"]["Median"]
        allocated = case["Memory"]["BytesAllocatedPerOperation"]
        if name in rows or not math.isfinite(median) or median <= 0 or not math.isfinite(allocated) or allocated < 0:
            raise ValueError(f"Invalid or duplicate result for {name}")
        rows[name] = median, allocated
    if rows.keys() != LIMITS.keys():
        raise ValueError(f"Unexpected or missing cases: {sorted(rows.keys() ^ LIMITS.keys())}")
    return rows


def compare(current, baseline):
    print("| Benchmark | Median ns | Time change | B/op | Base B/op | Limit B/op |")
    print("|---|---:|---:|---:|---:|---:|")
    failed = False
    for name, limit in LIMITS.items():
        median, allocated = current[name]
        change = previous = "—"
        if baseline:
            old_median, previous = baseline[name]
            ratio = median / old_median
            change = f"{ratio - 1:+.1%}"
            if ratio > 1.25:
                change += " ⚠️"
        if allocated > limit:
            failed = True
            name += " ❌"
        print(f"| {name} | {median:,.1f} | {change} | {allocated} | {previous} | {limit} |")
    registration = current["CreateContextWithCustomExtensions"][1] - current["CreateContext"][1]
    print(f"\nAdditional allocations for manual registration: {registration} B/op (limit 512).")
    if registration > 512:
        failed = True
    scope = current["ResolveDIContext"][1] - current["CreateContextWithCustomExtensions"][1]
    print(f"\nAdditional allocations for a fresh DI scope: {scope} B/op (limit 1024).")
    if scope > 1024:
        failed = True
    for operation in ("Compile", "Cached"):
        manual_time, manual_bytes = current[operation + "ManualContext"]
        di_time, di_bytes = current[operation + "DIContext"]
        ratio = di_time / manual_time
        print(f"\n{operation} DI vs manual: {ratio - 1:+.1%} time, {di_bytes - manual_bytes:+} B/op."
              + (" ⚠️" if ratio > 1.25 else ""))
        if di_bytes > manual_bytes:
            print("❌ DI introduced additional allocations.")
            failed = True
    print("\n⚠️ Timings over 25% slower need review. ❌ Allocation limits are enforced.")
    return int(failed)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("current", type=Path)
    parser.add_argument("--base", type=Path)
    args = parser.parse_args()
    raise SystemExit(compare(read_results(args.current), read_results(args.base) if args.base else None))
