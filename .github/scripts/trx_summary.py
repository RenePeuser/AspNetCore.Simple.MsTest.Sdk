#!/usr/bin/env python3
"""Renders TRX files as a GitHub step summary (markdown) - one table row per test suite.

usage: trx_summary.py <title> <trx-directory>

Writes to $GITHUB_STEP_SUMMARY when set, else to stdout. Never fails the job: the test step itself decides that.
"""
import os
import sys
import glob
import xml.etree.ElementTree as ET
from datetime import datetime

NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}


def parse_time(value):
    # TRX times carry 7 fractional digits and an offset: 2026-12-18T10:00:00.1234567+00:00
    head, _, rest = value.partition(".")
    if not rest:
        return datetime.fromisoformat(value)
    digits = "".join(c for c in rest if c.isdigit())[:6]
    tail = rest[len("".join(c for c in rest if c.isdigit())):]
    return datetime.fromisoformat(f"{head}.{digits}{tail}")


def fmt(seconds):
    if seconds < 1:
        return f"{seconds * 1000:.0f}ms"
    if seconds < 60:
        return f"{seconds:.1f}s"
    return f"{int(seconds // 60)}m {seconds % 60:.0f}s"


def read_suite(path):
    root = ET.parse(path).getroot()
    results = root.findall(".//t:UnitTestResult", NS)
    outcomes = [r.get("outcome", "") for r in results]
    passed = outcomes.count("Passed")
    failed = outcomes.count("Failed") + outcomes.count("Error") + outcomes.count("Timeout")
    skipped = len(outcomes) - passed - failed

    times = root.find("t:Times", NS)
    try:
        seconds = (parse_time(times.get("finish")) - parse_time(times.get("start"))).total_seconds()
    except Exception:
        seconds = 0.0

    failures = []
    for r in results:
        if r.get("outcome") in ("Failed", "Error", "Timeout"):
            message = r.findtext(".//t:ErrorInfo/t:Message", default="", namespaces=NS).strip()
            failures.append((r.get("testName", "?"), message.splitlines()[0] if message else ""))

    return {
        "name": os.path.splitext(os.path.basename(path))[0],
        "total": len(outcomes), "passed": passed, "failed": failed, "skipped": skipped,
        "seconds": seconds, "failures": failures,
    }


def main():
    title, directory = sys.argv[1], sys.argv[2]
    files = sorted(glob.glob(os.path.join(directory, "**", "*.trx"), recursive=True))
    out = []

    if not files:
        out.append(f"## ⚠️ {title} Test Results\n\nNo TRX files found in `{directory}`.\n")
    else:
        suites = [read_suite(f) for f in files]
        total = sum(s["total"] for s in suites)
        passed = sum(s["passed"] for s in suites)
        failed = sum(s["failed"] for s in suites)
        skipped = sum(s["skipped"] for s in suites)
        seconds = sum(s["seconds"] for s in suites)
        rate = (passed / total * 100) if total else 0.0
        icon = "✅" if failed == 0 else "❌"
        word = "suite" if len(suites) == 1 else "suites"

        out.append(f"## {icon} {title} Test Results — {len(suites)} {word}\n")
        out.append(f"**{total} tests** across {len(suites)} {word} in {fmt(seconds)} — {rate:.1f}% passed\n")
        parts = [f"✅ {passed} passed"]
        if failed:
            parts.append(f"❌ {failed} failed")
        if skipped:
            parts.append(f"⏭️ {skipped} skipped")
        out.append(" · ".join(parts) + "\n")

        out.append("| Suite | Tests | ✅ | ❌ | ⏭️ | Duration |")
        out.append("|:--|--:|--:|--:|--:|--:|")
        for s in suites:
            mark = "✅" if s["failed"] == 0 else "❌"
            out.append(f"| {mark} `{s['name']}` | {s['total']} | {s['passed']} | {s['failed']} | {s['skipped']} | {fmt(s['seconds'])} |")
        out.append("")

        for s in suites:
            if s["failures"]:
                out.append(f"<details open><summary>❌ {s['name']}: {len(s['failures'])} failed</summary>\n")
                for name, message in s["failures"][:50]:
                    out.append(f"- `{name}` — {message}")
                out.append("\n</details>\n")

    text = "\n".join(out) + "\n"
    target = os.environ.get("GITHUB_STEP_SUMMARY")
    if target:
        with open(target, "a", encoding="utf-8") as f:
            f.write(text)
    else:
        sys.stdout.buffer.write(text.encode("utf-8"))


if __name__ == "__main__":
    main()
