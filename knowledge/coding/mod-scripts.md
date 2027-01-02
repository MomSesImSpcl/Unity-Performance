# Mods with logic of their own: functions for mods, rights, multiplayer, progress, mod kit

Read this whole page when mods may contain scripts (Lua, WebAssembly), or when modded players meet in multiplayer. Mods that are only data need [mods](mods.md) and, from here, *Multiplayer*, *Progress* and *Mod kit*. Which engine, and its limits: [embedded scripting](../other-languages/embedded-scripting.md#scripts-from-strangers-what-to-switch-on).

**Start small.** A published function cannot be taken back without breaking mods. Begin with the five to ten functions that one real mod needs, write that mod yourself, and add more when modders ask.

## The functions a game offers

- **One assembly, one table.** Everything a mod can call is in one place (`game.…`), written for mods. Never hand over objects of the game, and no general function such as "call the method with this name" or "set this field": that is the whole game.
- **Ids instead of references**: a number or text that the game looks up on every call. Unknown or outdated ids give `nil`, no exception. Content is named `mod id:own name`; kinds are texts (`"fire"`), since the numbers of an enum shift.
- **Mods get told, they do not patch**: `on_start`, `on_tick`, `on_unit_died`. A missing event is a missing function of the game.
- **Ask for much at once.** The call across the border is the expensive part, so offer `units_near(x, y, radius)` with all values instead of a question per unit and value. Handing over arrays instead of single values took 0.4x of the time in Lua, 0.26 to 0.4x in WebAssembly ([figures](../../research/findings/MOD1.md)). No `on_tick` in every frame if ten times a second is enough.
- **Check every argument like a network message**: range, length, NaN, how often per second. Limits for everything a mod can create: units, sounds, texts, timers.
- **What no function gives out**: in games with others hidden positions, other players' data, chances and formulas the server keeps; in every game content that is not out yet, paths, keys and accounts.
- **Changes of the game's speed** go through the function the game itself uses for slow motion and pause. Setting `Time.timeScale` directly fights with [pause and hit stop](shake-hitstop.md), and a speed check reports honest players.

## Versions

- The number `api` in `mod.json` ([loader](mods.md#a-loader-to-start-from)) also stands for these functions. **New functions do not raise it**; a mod asks `if game.units_near then`. Raise it when a function goes away or means something else.
- Keep the old form for a while as a small function that calls the new one, and log once per mod that it is outdated. Say beforehand when it ends.
- Keep the sample mod of every supported number and load them all in a test before each release. That is the only proof that old mods still work.
- Names that mods use are never obfuscated, and stripping must not remove them.

## Rights

- A mod lists in `mod.json` what it wants (`"rights": ["spawn"]`), the player sees it in plain words before switching the mod on ("can create units"), and **what was not granted does not exist** in the mod's table. No check inside the function that somebody forgets.
- Few and coarse: about five. Nobody reads twenty.
- New rights in an update of a mod: ask again, the mod stays off until then.
- **Network, files and programs are no rights but a no.** A mod that may read other players' names and open a web address can send them away. If a mod must save something: a function that takes a table and puts it into the mod's section of the save, with a limit for its size.

## A script mod in Lua

For Lua-CSharp 0.5.8. Tried in IL2CPP and CoreCLR players with 24 hostile scripts: every one was stopped after at most 0.4 s. What it cannot stop is a mod that fills the memory, since this engine has no limit for it.

```csharp
/// <summary>One mod in Lua with the functions it was given and limits for every call. A mod that fails is off.</summary>
public sealed class ScriptMod
{
    /// <summary>Steps between two looks at the limits. Few, because one step can be a library function that works for long.</summary>
    private const int StepsPerCheck = 100;

    /// <summary>Steps that one call may take.</summary>
    private const int MaxSteps = 1_000_000;

    /// <summary>Time for one call. Long enough that a hiccup of the computer does not switch off an honest mod.</summary>
    private const long MaxMs = 200;

    /// <summary>What a mod may use of Lua itself. Everything else is removed, also what a later version of the library adds.</summary>
    private static readonly HashSet<string> Allowed = new(StringComparer.Ordinal)
    {
        "assert", "error", "getmetatable", "ipairs", "next", "pairs", "pcall", "rawequal", "rawget", "rawlen", "rawset", "select", "setmetatable", "tonumber", "tostring", "type", "xpcall",
        "math", "math.abs", "math.ceil", "math.cos", "math.floor", "math.fmod", "math.huge", "math.max", "math.min", "math.pi", "math.random", "math.sin", "math.sqrt",
        "string", "string.byte", "string.char", "string.len", "string.lower", "string.sub", "string.upper",
        "table", "table.concat", "table.insert", "table.remove", "table.sort",
    };

    private readonly LuaState _lua = LuaState.Create(LuaPlatform.Default);
    private readonly Stopwatch _clock = new();
    private readonly LuaFunction _limit;
    private int _stepsLeft;

    /// <summary>The functions for this mod, in Lua the table <c>game</c>. Put only those in that were granted.</summary>
    public LuaTable Game { get; } = new();

    /// <summary>Why the mod is off, or null.</summary>
    public string Problem { get; private set; }

    /// <summary>A mod without any function of the game.</summary>
    public ScriptMod()
    {
        _lua.MaxCallDepth = 120;
        _lua.OpenBasicLibrary();
        _lua.OpenMathLibrary();
        _lua.OpenStringLibrary();
        _lua.OpenTableLibrary();
        Keep(_lua.Environment, "");
        foreach (string library in new[] { "math", "string", "table" }) Keep(_lua.Environment[library].Read<LuaTable>(), library + ".");
        _lua.Environment["game"] = Game;
        _limit = new LuaFunction("limit", (call, _) =>
        {
            // Not a LuaRuntimeException: a mod could catch that with pcall.
            if ((_stepsLeft -= StepsPerCheck) < 0 || _clock.ElapsedMilliseconds > MaxMs) throw new OperationCanceledException();
            return new ValueTask<int>(call.Return());
        });
    }

    /// <summary>Runs the file of the mod once, so that its functions exist.</summary>
    /// <param name="source">Text of the script. Limit its length before.</param>
    public void Load(string source) => Run(() => _lua.Load(source, "mod", null));

    /// <summary>Calls a function of the mod, if it has it.</summary>
    /// <param name="name">For example <c>on_tick</c>.</param>
    /// <param name="value">What the function gets.</param>
    public void Call(string name, LuaValue value)
    {
        if (Problem == null && _lua.Environment[name].TryRead(out LuaFunction function)) Run(() => function, value);
    }

    private static void Keep(LuaTable table, string prefix)
    {
        var names = new List<LuaValue>();
        foreach (KeyValuePair<LuaValue, LuaValue> entry in table) names.Add(entry.Key);
        foreach (LuaValue name in names) if (!Allowed.Contains(prefix + name)) table[name] = LuaValue.Nil;
    }

    private void Run(Func<LuaFunction> function, LuaValue value = default)
    {
        if (Problem != null) return;
        _stepsLeft = MaxSteps;
        _clock.Restart();
        try
        {
            LuaFunction found = function();
            _lua.SetHook(_limit, "", StepsPerCheck);
            _lua.Push(value);
            _lua.Pop(_lua.RunAsync(found, 1, default).Result);   // finished at once, as long as no function of the game waits
        }
        catch (Exception e)
        {
            bool late = _stepsLeft < 0 || _clock.ElapsedMilliseconds > MaxMs;
            Problem = late ? "took too long" : (e as AggregateException)?.InnerException?.Message ?? e.Message;
        }
    }
}
```

```csharp
var mod = new ScriptMod();
mod.Game["api"] = 3;
mod.Game["units_near"] = new LuaFunction("units_near", (call, _) =>
{
    double x = call.GetArgument<double>(0), y = call.GetArgument<double>(1), radius = call.GetArgument<double>(2);
    var found = new LuaTable();
    if (!double.IsFinite(x) || !double.IsFinite(y) || !(radius is >= 0 and <= 50)) return new ValueTask<int>(call.Return(found));   // also refuses NaN
    …   // only what this player may see: found[++n] = a table with id, x, y, health
    return new ValueTask<int>(call.Return(found));
});
if (granted.Contains("spawn")) mod.Game["spawn"] = …;
mod.Load(source);
mod.Call("on_tick", 0.1);
```

- **Show `Problem` with the name of the mod**, and the time each mod took per frame next to it. Otherwise the game is blamed for a slow mod.
- **After a stop the mod is off**: it may have stopped in the middle of its own work. A button "try again" makes a new `ScriptMod`.
- `Call` makes a little garbage for the lambda, which does not matter for some events per second. For many mods in every frame keep the `LuaFunction` and reuse one table for the values.
- **The engine can have holes.** Keep it current, be able to switch script mods off without an update of the game if the game has a server anyway, and never run it with more rights than the game needs.

## Multiplayer

| Part of a mod | Runs | May |
| --- | --- | --- |
| **client** | on the player's computer | display, sound, interface. It sees what this client knows anyway, so look at the client's functions for hidden things once more |
| **server** | where the match is decided (server or host) | rules, units, rewards, by the functions for servers |
| **shared** | on both | data that both must know: items, levels, names |

- The same script on both sides does not stay in step by itself. The server decides and sends the result.
- **Messages of a mod** go through one channel of the game with the mod's id, a limit for length and number per second. On the server they are [requests of a player](player-requests.md) like any other.
- **Joining**: the server sends its list (id, version, hash, side). The client compares and shows what is missing, what differs and what is too much. Mods only for the client's display need not match, unless the server says so.
- **Nothing that came by joining starts without a yes.** Show name, author, size, source and rights. A download goes through the same checks as any mod and is only active on servers that want it. C# mods never come this way.
- A hash finds different versions between honest players. It does not prove what a client runs.
- A server with mods says so in the list of servers, before joining.

## Progress with mods

- **The save notes which mods it was played with**, and a mark "played with mods that change the game" stays for good. Mods for display only do not set it.
- Before the first start of an old save with such mods: make a copy and say so. Afterwards the way back is the copy.
- What a missing mod left in the save stays there untouched ([save data](save-data.md)).
- **Separate what others compare**: rankings and ranked matches take no results with that mark. Whether achievements count, the owner of the project decides; in a game for one alone there is no need to forbid it.

## Mod kit

What modders get, as a download or repository of its own:

- a description of the data formats and functions, with units and limits, made from the code if possible; for Lua also a file with the names and types for the editor (`---@meta`)
- **two or three small sample mods that work**, one of them with everything in `mod.json`. Most mods begin as a copy of them
- a way to check: start the game with a folder and get all problems as text, by the same loader as in the game
- where logs are, how to reload, what is allowed (selling, brands, adult content; the owner decides)
- only if mods bring AssetBundles: an empty Unity project with the right version, and the list of allowed components

**Not in it**: source code or internal tools of the game, keys, bought assets (the license of the Asset Store allows them inside a game, not in a kit), the game's own protected bundles, content that is not out yet.

## Later, when the game needs it

The format above stays the same with all three, so nothing has to be prepared.

- **Steam Workshop, mod.io**: they deliver folders, and the loader takes folders.
- **Reload while playing**, for modders: throw the `ScriptMod` away, make a new one, hand over what the old one returned from `on_save`.
- **Visual scripting**: an editor that writes the same scripts.

## Tests

Mod without a right calls its function; endless loop in `on_start` and in `on_tick`; endless recursion; wrong types, NaN, unknown ids, a text of 10 MB; a thousand units per call; the mod goes on after an error with `pcall`; a save with a mod that is gone; joining with a missing, an older and a changed mod; the sample mods of older `api` numbers. Each time the game goes on and names the mod.
