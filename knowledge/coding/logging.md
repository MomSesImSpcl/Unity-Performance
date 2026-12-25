# Log calls, stack traces and debug drawing

`Debug.Log`, `Debug.DrawLine`, `Debug.DrawRay`, logs in release players.

- **Hot-path logs** go through your own `[Conditional]` method: `Debug.Log` allocates on every call and also runs in release players ([logging without garbage](../csharp-rules/write-zero-alloc-pools-boxing-logging.md)).
- Strip `Debug.DrawLine` and `Debug.DrawRay` from builds like log calls ([B16](unity-api-calls.md#log-calls): `[Conditional]` wrapper).
- **Release builds: set Stack Trace to None** for the log types you keep (Player Settings > Other Settings > Stack Trace, or `Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None)`). Collecting stack traces for errors and warnings logged in the wild (crash reporting) is expensive. New 6.6 projects default every log type to ScriptOnly. Per `Debug.Log`, ScriptOnly adds about 50-110 µs on IL2CPP release players and nothing on Mono release players (no trace is written); Full adds about 20-30 µs on both (Windows x64) and on IL2CPP writes the build machine's local source paths into player logs. Player Settings changes need a rebuild; `Application.SetStackTraceLogType` applies at run time.
- **Caller context without a stack trace**: give the log helper optional `[CallerMemberName]` and `[CallerLineNumber]` parameters; the compiler passes literals at each call site, no stack walk. `[CallerFilePath]` embeds the source path the compiler saw: check a player build for local paths before using it.
