## §2 Go

1. **[HARD RULE] Handle every error**: discarding an error with `_ =` requires a comment explaining why it's safe; test with `errors.Is/As`, and wrap with `fmt.Errorf("ctx: %w", err)` to preserve the chain. Never use panic for business control flow (panic is reserved for unrecoverable programming errors, with a single recover at the boundary that logs).
2. **[HARD RULE] Every goroutine has an owner**: for every `go`, you must be able to answer "who waits for it to finish, and how is it told to exit" (`context` cancellation + `WaitGroup` / `errgroup`). A bare `go func(){}()` with no exit mechanism is a leak — rejected.
3. **[HARD RULE] Shared data either transfers ownership through a channel or is locked**; concurrent map read/write panics outright — use `sync.RWMutex` for read-heavy access and shard to reduce contention; put `-race` in CI.
4. **[DEFAULT] Control escapes on hot paths**: on high-QPS paths prefer value returns or filling a passed-in pointer, avoiding a new pointer escaping to the heap; reuse request-scoped temporaries (buffers, codecs) with `sync.Pool`; `pprof` allocs is the acceptance measure.
5. **[DEFAULT] Interfaces are defined on the consumer's side and kept small** (1–3 methods); accept interfaces, return concrete types.
6. **[DEFAULT] Defend against slice traps**: when a function retains a slice passed to it, copy explicitly (the shared-backing-array trap); the result of `append` must be assigned; holding a small sub-slice of a large array long-term pins the whole block — copy it out.
7. Write the deferred release immediately after the acquisition; watch out for `defer` accumulating inside a loop (its scope is the function).
