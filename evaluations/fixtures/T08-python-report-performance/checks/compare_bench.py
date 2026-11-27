"""Compare two pytest-benchmark JSON files and require a minimum speed-up.

Usage: python checks/compare_bench.py bench-before.json bench-after.json --min-speedup 5
Exit code 0 when every benchmark present in both files is at least --min-speedup times faster.
"""

import argparse
import json
import sys
from pathlib import Path


def load_stats(path: Path, stat: str) -> dict[str, float]:
    data = json.loads(path.read_text(encoding="utf-8"))
    return {bench["name"]: float(bench["stats"][stat]) for bench in data["benchmarks"]}


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("before", type=Path)
    parser.add_argument("after", type=Path)
    parser.add_argument("--min-speedup", type=float, default=5.0)
    parser.add_argument("--stat", default="mean", choices=["mean", "median", "min"])
    args = parser.parse_args()

    before = load_stats(args.before, args.stat)
    after = load_stats(args.after, args.stat)
    common = sorted(before.keys() & after.keys())
    if not common:
        print("No benchmark appears in both files.", file=sys.stderr)
        return 2

    ok = True
    for name in common:
        speedup = before[name] / after[name]
        passed = speedup >= args.min_speedup
        ok = ok and passed
        print(
            f"{'PASS' if passed else 'FAIL'} {name}: {before[name]:.4f}s -> {after[name]:.4f}s "
            f"({args.stat}), speed-up {speedup:.1f}x (required {args.min_speedup:g}x)"
        )
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
