# Unity performance optimization

This skill sets the targets, establishes the disciplines, and points at what is easy to miss. The actual optimization ability comes from your own algorithmic repertoire, your understanding of engine internals, and the community practice you know. The reference files are a safety-net sweep before delivery, not a ceiling on what you produce. If every finding in a pass maps to a numbered checklist entry, that usually doesn't mean the code is clean — it means you didn't explore enough.

## 1. Acceptance criteria

Four non-negotiable targets. Every piece of performance work is accepted against them.

- **Frame budget**: 60 FPS means 16.6 ms per frame, 30 FPS means 33.3 ms. Every optimization must answer "where does this frame's time get saved."
- **Zero GC on hot paths**: code that runs every frame (Update, LateUpdate, coroutine bodies, UI refreshes, network packet handling) must hit GC Alloc = 0 B/frame. This is a hard standard, not a best effort.
- **Correct algorithmic order**: hot-path complexity must match the data scale. O(n²) paired with an n that can grow is a defect unless you produce evidence bounding n.
- **Passes on device**: the final measure is measured frame rate, peak memory (PSS on Android; the Profiler's `System Used Memory` counter on every platform), and thermals on the target low-end device — not editor numbers.
