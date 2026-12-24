## §3 Review time: PR checklist (walk every hot-path change through it)

1. Does a new `new` (object / array / collection) enter a hot path? Which buffer or pool tier does it use?
2. Does the lambda capture anything? (Require a `static` lambda or explicit state passing.) Is a method group converted to a delegate? (Under C# 9 each conversion allocates a new delegate: cache it in a `static readonly` field.)
3. Are there LINQ calls, `foreach` over an interface type, or `params` calls?
4. Strings: any concatenation, interpolation, or ToString? Does the logging have `[Conditional]`?
5. Boxing: does a value type go through object / an interface / a non-generic API?
6. Are all return paths for pooled objects covered? Does the exception path (try/finally) return too? Are reference fields cleared?
7. New async points: will they most often complete synchronously? Is it UniTask (`Awaitable` only where its idle-cost or allocation edge decides) rather than Task?
8. Event subscription: any runtime `+=` with an anonymous method? Is unsubscription symmetric?
9. Third-party calls: is this SDK function clean in the Profiler (checking once is enough — record it)?
10. Guardrails: where is the allocation assertion or Analyzer coverage for this change?
