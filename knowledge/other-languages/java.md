## §4 Java

1. **[HARD RULE] Avoid autoboxing on hot paths**: on high-frequency paths, replace `List<Integer>` / `Map<Long,V>` with primitive arrays or a primitive collection library (fastutil, Eclipse Collections); boxing and unboxing inside a loop is a major invisible allocator.
2. **[HARD RULE] Concurrency discipline for mutable shared state**: prefer immutability (records, final fields); use the `java.util.concurrent` family for shared containers, never a bare HashMap under concurrency; document lock granularity and ordering, and never acquire nested locks out of order.
3. **[DEFAULT] GC remediation follows the same shape as C#**: pool or reuse high-frequency temporaries (request contexts, codec buffers) via ThreadLocal; use a reused `StringBuilder(cap)` for string concatenation in loops; keep Stream chains off hot paths (use a for loop), while low-frequency code can do as it likes. Acceptance uses GC logs / JFR allocation profiling, not intuition.
4. **[DEFAULT] try-with-resources everywhere**; layer exceptions: convert checked exceptions to runtime exceptions with context at the boundary, never empty-catch, and never use exceptions for control flow.
5. **[DEFAULT] Give collections an initial capacity**; `equals`/`hashCode` come in pairs and use immutable fields; the fields of an object used as a HashMap key may not be mutated afterwards.
6. API surface discipline: return an immutable wrapper or a copy of a collection; never hand out the internal collection raw (which lets outsiders mutate your internals).
