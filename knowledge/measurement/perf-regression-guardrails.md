## 4. Performance regression guardrails (holding on to "extreme")

Finishing the optimization isn't the end — without guardrails, one casual refactor three months later gives it all back:

1. Write the benchmark for each critical hot function as a **repeatable test** and commit it: for Unity code a Unity Performance Test in a player of the shipping backend; a BenchmarkDotNet project measures CoreCLR, or Unity's Mono as a standalone runtime (in a Mono player only with workarounds, not advised), not IL2CPP (0.15.8; 0.16.0-preview.2 by IL read) or Burst ([limits](benchmarkdotnet.md)).
2. Run it periodically in CI, compare against the baseline, and alert when regression exceeds a threshold (say 15%).
3. Put a header comment on the hot function: "This function is a performance hotspot; changes require re-running XxxBench. Baseline: mean X ns / 0 B" — a warning sign for future maintainers (including AI).
