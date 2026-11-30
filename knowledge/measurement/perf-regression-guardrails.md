## 4. Performance regression guardrails (holding on to "extreme")

Finishing the optimization isn't the end — without guardrails, one casual refactor three months later gives it all back:

1. Write the benchmark for each critical hot function as a **repeatable test** (a BenchmarkDotNet project / a Unity Performance Test) and commit it.
2. Run it periodically in CI, compare against the baseline, and alert when regression exceeds a threshold (say 15%).
3. Put a header comment on the hot function: "This function is a performance hotspot; changes require re-running XxxBench. Baseline: mean X ns / 0 B" — a warning sign for future maintainers (including AI).
