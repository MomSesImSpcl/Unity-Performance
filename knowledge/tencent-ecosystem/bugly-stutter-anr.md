## §4 Stutter and ANR: Bugly's monitoring principle plus remediation criteria

You have to understand the monitoring principle to read the reported data:

- **Monitoring principle** (official docs): stutter is determined by checking the main thread's message loop (runloop) execution period; the main thread's call stack is sampled at **60 times per second** by default; exceeding the threshold (5 s by default) marks it as a suspected ANR.
- **The long-message criterion**: ANR reports carry the UI thread's message dispatch timeline from just before the ANR — **any single message with Wall Time > 200 ms is deemed a long-running message**, and that is what you remediate.
- **The remediation sequence**: (1) find the long-running message in the pre-ANR message timeline → (2) map it to the sampled stack (down to the function) → (3) fix by category: move synchronous IO, lock waits, and Binder calls off the main thread ([main-thread scheduling techniques](../jobs-burst-dots/main-thread-scheduling.md), background threads), which on the Unity side corresponds to "keep only rendering and light logic on the main thread"; infinite loops and very long computations get an algorithm change or frame slicing.
- **Treating stutter that doesn't reach ANR**: enable stutter monitoring and reporting → aggregate stutter stacks by scene tag → reproduce the top stacks with PerfDog + a cloud device → attribute in the Profiler (for the loop see [field remediation loop](field-remediation-loop.md)).
- Same idea on iOS: main-thread runloop monitoring, with deadlock detection as its own category — mind the lock acquisition ordering discipline.
