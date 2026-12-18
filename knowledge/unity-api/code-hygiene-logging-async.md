# Code hygiene: logging, Regex, async

## Logging and debug drawing

- Strip `Debug.DrawLine` and `Debug.DrawRay` from builds like log calls ([B16](antipatterns-b10-b17.md): `[Conditional]` wrapper).
- **Release builds: set Stack Trace to None** for the log types you keep (Player Settings > Other Settings > Stack Trace, or `Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None)`). Collecting stack traces for errors and warnings logged in the wild (crash reporting) is expensive. New 6.6 projects default every log type to ScriptOnly. Per `Debug.Log`, ScriptOnly adds about 50-110 µs on IL2CPP release players and nothing on Mono release players (no trace is written); Full adds about 20-30 µs on both (Windows x64) and on IL2CPP writes the build machine's local source paths into player logs. Player Settings changes need a rebuild; `Application.SetStackTraceLogType` applies at run time.

## Regex

`Regex` allocates and parses its pattern. Not on hot paths: replace it with span-based parsing, or at minimum create one `static readonly Regex` (with `RegexOptions.Compiled` where the runtime supports it) instead of the static `Regex.IsMatch(input, pattern)` helpers.

## Async work on MonoBehaviours

Pass `destroyCancellationToken` (Unity 2022.2+; `Awaitable` needs 2023.1+ / Unity 6) to the awaits of a MonoBehaviour that must be interrupted when it is destroyed, so the work stops when the object is destroyed instead of touching a dead object (the risk in [B18](antipatterns-b18-b20.md)):

```csharp
private async Awaitable BlinkAsync()
{
    await Awaitable.WaitForSecondsAsync(0.5f, destroyCancellationToken);
    // Not reached after destruction: the await throws OperationCanceledException.
    _renderer.enabled = false;
}
```

Let the `OperationCanceledException` end the method; don't catch-and-continue.

The token has a cost: it adds 48 B per `NextFrameAsync`/`EndOfFrameAsync` await (Mono x64), and one token passed to many pending awaits makes each cancellation scan every pending wait and throw one exception per cancelled await, so cancelling them together is O(n²): milliseconds with a few hundred, seconds with tens of thousands. Where the wait need not be interrupted, check `destroyCancellationToken.IsCancellationRequested` after the await instead, and keep the awaits few (one loop per system rather than one per object).
