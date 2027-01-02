# Log calls, stack traces and debug drawing

`Debug.Log`, `Debug.DrawLine`, `Debug.DrawRay`, logs in release players, a log window in the game, log lines in bug reports, console commands for testers.

- **Hot-path logs** go through your own `[Conditional]` method: `Debug.Log` allocates on every call and also runs in release players ([logging without garbage](garbage.md#log-calls)).
- Strip `Debug.DrawLine` and `Debug.DrawRay` from builds like log calls ([B16](unity-api-calls.md#log-calls): `[Conditional]` wrapper).
- **Release builds: set Stack Trace to None** for the log types you keep (Player Settings > Other Settings > Stack Trace, or `Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None)`). Collecting stack traces for errors and warnings logged in the wild (crash reporting) is expensive. New 6.6 projects default every log type to ScriptOnly. Per `Debug.Log`, ScriptOnly adds about 50-110 µs on IL2CPP release players and nothing on Mono release players (no trace is written); Full adds about 20-30 µs on both (Windows x64) and on IL2CPP writes the build machine's local source paths into player logs. Player Settings changes need a rebuild; `Application.SetStackTraceLogType` applies at run time.
- **Caller context without a stack trace**: give the log helper optional `[CallerMemberName]` and `[CallerLineNumber]` parameters; the compiler passes literals at each call site, no stack walk. `[CallerFilePath]` embeds the source path the compiler saw: check a player build for local paths before using it.

## Log window in the game, log lines in a bug report: logMessageReceivedThreaded

For a console or log window in a build, for sending the last log lines with a bug report or crash report, and for counting errors.

- **Subscribe to `Application.logMessageReceivedThreaded`, not to `logMessageReceived`.** The second one never shows lines from other threads: `Task.Run`, network callbacks, plugins. The first one brings the lines of the main thread too, so one subscription is enough.
- **The handler runs on any thread, several at once.** It copies the line under a lock and returns. No Unity API, no UI, no `Debug.Log` in it. The main thread takes all lines once per frame.
- **Fixed room.** A loop of errors must not eat the memory: lines over the room of one frame are counted, not kept. The first ones stay, because they explain the others.
- **Equal lines are counted, not repeated.** Otherwise one error per frame pushes the line that explains it out of the list. The key is type, text and stack trace: an error with the text of an earlier message stays an error.

```csharp
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public struct LogLine
{
    public string Text, Stack;
    public LogType Type;
    public int Frame, Count;                                            // Frame of the last one, Count of equal ones
}

// Collects the log of all threads for a log window and for bug reports. Create it at start-up, call Collect once per frame, Dispose at the end.
public sealed class LogLines : IDisposable
{
    const int MaxText = 2000;
    readonly object gate = new object();
    LogLine[] incoming, taken;
    int incomingCount, dropped, frame;                                  // under the lock
    readonly LogLine[] kept;                                            // ring: main thread only
    readonly Dictionary<(int, string, string), int> places = new Dictionary<(int, string, string), int>();
    int next;

    public int Count => places.Count;
    public int Dropped { get; private set; }
    public LogLine this[int age] => kept[(next - 1 - age + 2 * kept.Length) % kept.Length];   // 0: the newest

    public LogLines(int perFrame, int keep)
    {
        incoming = new LogLine[perFrame]; taken = new LogLine[perFrame]; kept = new LogLine[keep];
        Application.logMessageReceivedThreaded += Receive;
    }

    public void Dispose() => Application.logMessageReceivedThreaded -= Receive;

    // Any thread, also several at once. No Unity API and no log call in here.
    void Receive(string text, string stack, LogType type)
    {
        lock (gate)
        {
            if (incomingCount == incoming.Length) { dropped++; return; }
            incoming[incomingCount++] = new LogLine { Text = text, Stack = stack, Type = type, Frame = frame, Count = 1 };
        }
    }

    public void Collect()
    {
        int count;
        lock (gate)
        {
            (incoming, taken) = (taken, incoming);
            count = incomingCount; incomingCount = 0;
            Dropped += dropped; dropped = 0;
            frame = Time.frameCount;
        }
        for (int i = 0; i < count; i++) Keep(taken[i]);
        Array.Clear(taken, 0, count);                                   // lets go of the strings
    }

    void Keep(LogLine line)
    {
        line.Text = Cut(line.Text); line.Stack = Cut(line.Stack);
        if (places.TryGetValue(Key(line), out int at)) { kept[at].Count++; kept[at].Frame = line.Frame; return; }
        if (kept[next].Count > 0) places.Remove(Key(kept[next]));
        kept[next] = line;
        places.Add(Key(line), next);
        next = (next + 1) % kept.Length;
    }

    static (int, string, string) Key(in LogLine l) => ((int)l.Type, l.Text, l.Stack);
    static string Cut(string s) => s?.Length > MaxText ? s.Substring(0, MaxText) : s;

    // Oldest first. The text can hold names, paths and addresses: show it to the player before it is sent.
    public string Report()
    {
        var sb = new StringBuilder();
        if (Dropped > 0) sb.Append(Dropped).Append(" lines dropped\n");
        for (int age = Count - 1; age >= 0; age--)
        {
            LogLine l = this[age];
            sb.Append('[').Append(l.Frame).Append("] ").Append(l.Type).Append(" x").Append(l.Count).Append(' ').Append(l.Text).Append('\n').Append(l.Stack).Append('\n');
        }
        return sb.ToString();
    }
}
```

The window costs next to nothing compared with the log calls: one `Debug.Log` took 4.2 / 4.3 µs and 112 B (CoreCLR) without a stack trace, 52 / 41 µs and 13,340 B with `ScriptOnly` (6000.7.1f1, i7-5930K, IL2CPP Master / CoreCLR release players). The subscription was lost in the noise of that and added no garbage; `Collect` took 0.11 / 0.20 µs per line.

## Set up the log window and the bug report: privacy, start-up, release builds

- **In a release build** keep it for bug reports: 200 lines are enough. The window only in test builds, in [an assembly of its own](assemblies-packages.md) with a define constraint, and nothing in scenes or `Resources` that refers to it.
- **The player sees the report before it is sent and can refuse.** Lines can hold names, folders with the user name, addresses and tokens. What must not be in a log at all: [player data](accounts-api.md#player-data).
- **Create it before the first scene** (`[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]`), else the errors of the start are missing. Call `Dispose` when Play mode ends: the event is static and [keeps the old subscriber](static-state.md) when the domain is not reloaded.
- **The window**: a list that builds only its visible rows ([UI Toolkit](ui-toolkit-lists.md), [uGUI](ugui-lists.md)), filled only while it is open. No `OnGUI`: [it costs every frame](timers-events.md), also while the window is closed.
- Unity's own console in the player exists only in development builds and opens at the first error; `Debug.developerConsoleEnabled = false` keeps it closed.

## Console commands for testers: give gold, skip level

```csharp
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Text commands for testers. Every command is added by name in code: no search for attributes at start-up, nothing for stripping to remove.
public sealed class CommandTable
{
    readonly SortedDictionary<string, (string Help, Action<string[]> Run)> commands = new SortedDictionary<string, (string, Action<string[]>)>(StringComparer.OrdinalIgnoreCase);

    public void Add(string name, string help, Action<string[]> run) => commands.Add(name, (help, run));

    // "gold 500" runs the command gold with { "500" }. Returns what to show. shortcut: no quotes, an argument cannot contain a space.
    public string Run(string line)
    {
        string[] words = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return "";
        if (!commands.TryGetValue(words[0], out var command))
        {
            var all = new List<string>();
            foreach (var c in commands) all.Add(c.Key + " " + c.Value.Help);
            return string.Join("\n", all);
        }
        try { command.Run(words[1..]); return "ok"; }
        catch (Exception e) { Debug.LogException(e); return words[0] + " " + command.Help; }
    }

    // Same result in every language: "1.5" is one and a half.
    public static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);
}
```

```csharp
commands.Add("gold", "<amount>", a => wallet.Add(long.Parse(a[0], CultureInfo.InvariantCulture)));
```

- **Numbers with `CultureInfo.InvariantCulture`**, else "1.5" is 15 on a German system. Money and other whole numbers with `long.Parse`: a `float` is exact only up to 16,777,216.
- Commands added in code, not found by a search for attributes through all assemblies: the search costs time at each start, and code stripping removes methods that only reflection calls.
- **The code itself must be missing in the release build**, not only the window, and in multiplayer a command is a request that the server checks: [developer commands](accounts-api.md#admin-debug-and-moderation).
