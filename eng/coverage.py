"""Measure each production assembly with its own .NET 10 tests."""
import argparse
from html import escape
import json
import os
from pathlib import Path
import subprocess
import tempfile

PROJECTS = ("Expressive", "Expressive.Editor", "Expressive.DependencyInjection",
            "Expressive.Generators", "Expressive.Documentation.Generators")


def collect(root, output, tool):
    output.mkdir(parents=True, exist_ok=True)
    for project in PROJECTS:
        tests = Path("Source") / (project + ".Tests")
        dll = tests / "bin/Release/net10.0" / (project + ".Tests.dll")
        # Keep local PDB paths for Coverlet. Release CI builds otherwise map sources to /_/.
        subprocess.run(["dotnet", "build", tests, "-c", "Release", "-f", "net10.0",
                        "-p:GeneratePackageOnBuild=false", "-p:ContinuousIntegrationBuild=false"], cwd=root, check=True)
        subprocess.run([tool, dll, "--target", "dotnet", "--targetargs", f"vstest {dll}",
                        "--include", f"[{project}]*", "--format", "json",
                        "--output", output / (project + ".json")],
                       env=dict(os.environ, DOTNET_ROLL_FORWARD="Major"), cwd=root, check=True)


def read(directory, project):
    path = directory / (project + ".json")
    files = json.loads(path.read_text()).get(project + ".dll")
    if not files:
        raise ValueError(f"Missing coverage for {project}.dll in {path}. Check PDB source paths.")
    lines, branches, missed = [], [], []
    for name, classes in files.items():
        uncovered, partial = set(), set()
        for methods in classes.values():
            for method in methods.values():
                for line, hits in method["Lines"].items():
                    lines.append(hits > 0)
                    if not hits:
                        uncovered.add(int(line))
                for branch in method["Branches"]:
                    branches.append(branch["Hits"] > 0)
                    if not branch["Hits"]:
                        partial.add(branch["Line"])
        if uncovered or partial:
            missed.append((Path(name).name, uncovered, partial))
    if not lines or not branches:
        raise ValueError(f"No usable coverage for {project}")
    return (sum(lines) / len(lines), sum(branches) / len(branches)), missed


def report(output, compare):
    summary = ["## .NET 10 unit test coverage", "",
               "| Assembly | Lines | Change | Branches | Change |",
               "|---|---:|---:|---:|---:|"]
    html = ['<!doctype html><meta charset="utf-8"><title>Test coverage</title>',
            '<style>body{font:16px system-ui;max-width:72rem;margin:3rem auto}td,th{padding:.5rem;text-align:left;vertical-align:top}tr:nth-child(even){background:#eef3fa}</style>',
            '<h1>Uncovered lines and branches</h1>']
    failed = False
    for project in PROJECTS:
        current, missed = read(output / "candidate", project)
        base = read(output / "base", project)[0] if compare else None
        cells = [project]
        for index, ratio in enumerate(current):
            delta = "—"
            if base:
                difference = ratio - base[index]
                delta = f"{difference * 100:+.2f} pp"
                if difference < 0:
                    failed = True
                    delta += " ❌"
            cells.extend([f"{ratio:.2%}", delta])
        summary.append("| " + " | ".join(cells) + " |")
        html.append(f"<h2>{project}</h2><p>Lines {cells[1]} ({cells[2]}) · Branches {cells[3]} ({cells[4]})</p>")
        html.append("<table><tr><th>File</th><th>Unexecuted lines</th><th>Lines with missed branches</th></tr>")
        for name, lines, branches in sorted(missed, key=lambda item: -len(item[1])):
            html.append(f"<tr><td>{escape(name)}</td><td>{numbers(lines)}</td><td>{numbers(branches)}</td></tr>")
        html.append("</table>")
    (output / "index.html").write_text("\n".join(html), encoding="utf-8")
    print("\n".join(summary))
    if "GITHUB_STEP_SUMMARY" in os.environ:
        with open(os.environ["GITHUB_STEP_SUMMARY"], "a", encoding="utf-8") as stream:
            print("\n".join(summary), file=stream)
    return int(failed)


def numbers(values):
    return ", ".join(map(str, sorted(values))) or "—"


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("--base", type=Path, help="Path to a separate base checkout")
    args = parser.parse_args()
    output = args.output.resolve()
    with tempfile.TemporaryDirectory() as tools:
        subprocess.run(["dotnet", "tool", "install", "coverlet.console", "--version", "6.0.4",
                        "--tool-path", tools], check=True)
        tool = Path(tools) / ("coverlet.exe" if os.name == "nt" else "coverlet")
        if args.base:
            collect(args.base, output / "base", tool)
        collect(Path(__file__).resolve().parents[1], output / "candidate", tool)
    raise SystemExit(report(output, args.base is not None))
