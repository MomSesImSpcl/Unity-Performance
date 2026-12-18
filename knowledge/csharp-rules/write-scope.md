# Unity C# write-time rules

Apply these whenever you write or edit Unity C# code. They are the plugin's C#/Unity hard rules in one place, so a writing task doesn't need the review protocol or the other languages' rules. Repository conventions take precedence over [DEFAULT] items; [HARD RULE] items are what a review will fail.

**Hot path** = runs every frame or at high frequency: Update/LateUpdate/FixedUpdate, coroutine loop bodies, combat, UI refresh, network send/receive, spawn/despawn peaks, and any path every user interaction goes through. Cold paths (editor tools, one-off scripts, initialization) put readability first. As a recommended default, initialization counts as cold only outside play, and loading work such as pool warm-up can still cause load hitches.

## Before and after writing

- State the scope first: hot or cold, and which project conventions you follow.
- Hot-path code ships with its complexity, the upper bound of N, and its allocation profile (0 B/frame, or what allocates and when). [HARD RULE]
- New modules state their responsibility in one sentence, their dependency direction and their interface surface.
