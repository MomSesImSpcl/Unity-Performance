# Text: show, build, compare, parse and log strings without garbage

Read this whole page before you write the code. It applies to every string made or compared at run time: score, gold, health and ammo labels, timers and countdowns, damage numbers, names with levels, tooltips, chat, text in save, config and network data, log lines, strings used as keys. API names: `string.Format`, `$"..."`, `ToString`, `StringBuilder`, `TryFormat`, `TMP_Text`, `SetText`, `SetCharArray`, `label.text`, `StartsWith`, `IndexOf`, `Compare`, `float.Parse`, `Enum.ToString`, `Debug.Log`. Figures are from Windows x64 players.

The goal: **no new string is produced at runtime**. Strings built once at load time may allocate; the rules for [comparing](#compare-and-search-strings) and for [float text](#float-and-double-as-text) hold for them too.

## Show numbers and composed text

```csharp
// ✗ Per frame: text.text = "Gold: " + gold;  or $"Gold: {gold}"
// ✓ Only when the value changed, the digits formatted into a stack buffer:
if (gold != _lastGold) { _lastGold = gold; _sb.Clear(); _sb.Append("Gold: ");
    Span<char> d = stackalloc char[11]; gold.TryFormat(d, out int n); _sb.Append(d.Slice(0, n)); label.SetText(_sb); }
```

- **Set text only when the shown value changes** (a dirty check, as `_lastGold` here).
- **Invariant text**: pre-generate all of it, instantiated once at load time from config and localization tables. A static label ("Score: ") and its changing number go into two text objects, so nothing is concatenated.
- **TextMeshPro (TMP), simplest**: `label.SetText("Gold: {0}", gold)`, 0 B. The arguments are `float`, so integers above 16,777,216 lose precision: write those digits yourself.
- **TextMeshPro, fastest**: digits written into a cached `char[]`, then `label.SetText(ReadOnlySpan<char>)` (0 B, faster than `SetText(format, …)` on 6000.7.1f1 Mono and IL2CPP Master) or `SetCharArray`.
- **`StringBuilder`**: not `_sb.Append(gold)`: the numeric `Append` overloads call `ToString` (current culture) and allocate a string per call. Format into a `Span<char>` with `TryFormat` as above.
- **Interpolation**: at C# 9, `$"Gold: {gold}"` lowers to `String.Format` and boxes `gold` (interpolated string handlers are C# 10), so not for text that changes often.
- **Small integers** (damage, gold, countdowns), also for targets that take only a `string` such as UI Toolkit `label.text`: build a cache table at startup and look the string up directly. The strings, 10,000 here, stay resident for the session. Values outside that range go through TextMeshPro's `SetText("{0}", n)` or a `char[]` + `SetCharArray`; where only a `string` fits, build it when the value changes.

```csharp
var numberCache = new string[10000]; for (int i = 0; i < numberCache.Length; i++) numberCache[i] = i.ToString();
```

## Build a string for other code

For strings that never reach TextMeshPro: file and network text, keys, `label.text`.

- **Where hot**: `string.Create` or hand span code, one allocation, the string itself. It was the fastest way for a line with four integers on IL2CPP and CoreCLR; when it only joins existing strings, it was not faster than `string.Join` or a cached `StringBuilder` on Mono x64.
- **Else** ZString, if the project has it, on a thread-static buffer (`CreateStringBuilder(true)` in a `using`: until that builder is disposed, `ZString.Format`, `Concat` and `Join` on that thread throw), or one long-lived `StringBuilder` per producer (numbers through `TryFormat`, as above). In the CoreCLR player a cached `StringBuilder` is as fast or faster than ZString.
- **ZString traps**: the default `CreateStringBuilder()` rents 64 KB that Unity's Mono throws away at every GC, so it allocates again (hardly ever on IL2CPP); use `using` and never pass a builder by value; floats, custom structs and enum formats have limits ([ZString](string-building.md#zstring)).

## Compare and search strings

- **Pass `StringComparison.Ordinal` where an API defaults to culture**: `==` and `string.Equals` are already ordinal; `Compare`, `CompareTo`, `StartsWith(string)`, `EndsWith(string)`, `IndexOf(string)` and sorts without a comparer use the current culture, which runs Mono's managed `SimpleCollator` in Mono and IL2CPP players alike. For a sort pass a cached `Comparison<string>` that calls `string.CompareOrdinal` ([sorting](lookups.md#sorting)), and use `string.CompareOrdinal(a, b)` instead of `CompareTo`. Culture costs 3.4-76x ordinal on Mono and 5-270x on IL2CPP ([numbers](../../numbers/text.md#culture-against-ordinal)).
- **Exception: lists shown to the player in alphabetical order** (item names, player names): sort them in culture order, with a cached `Comparison<string>` that calls `string.Compare(a, b, StringComparison.CurrentCulture)`. Sort once when the list changes, never per frame: 1,000 words took about 5 ms on Mono and IL2CPP. Everything else stays ordinal.
- **Hot equality on Mono only**: `a.Length == b.Length && string.CompareOrdinal(a, b) == 0`, at least 4x faster than `==` for equal-length strings of 9 to 100 chars. On IL2CPP `==` is already fast and that form is slower up to 23 chars.
- **Ignoring case**: `OrdinalIgnoreCase` beats lowercasing then comparing, and allocates nothing: give the dictionary the `StringComparer.OrdinalIgnoreCase` comparer instead of calling `ToLowerInvariant()` on each key. A hand ASCII-folding comparer is faster still.
- **Many different substrings in one text** (word filters, chat): not one `IndexOf` per word from about 16 words; on IL2CPP an automaton is faster from 4: [search for many substrings](text-parsing.md#search-for-many-substrings).

## Strings as keys

- Hot-path string keys are always converted to IDs (hashed or table-mapped to int at startup); runtime string matching on protocol field names is banned.
- For masses of small strings, consider an interning table or converting `string` to an `int` ID (hash once, compare ints everywhere). `string.Intern` never frees its strings on either backend: use your own table, which can be cleared, when strings come and go.
- Dictionaries with string keys: [keys](lookups.md#keys). Small key sets where a scan wins: [crossovers](lookups.md#dictionary-or-a-scan).

## Float and double as text

- **Text that must parse back to the same value** (save files, JSON, network text) uses `"G9"` (or `"R"`) for `float` and `"G17"` for `double`, always with `CultureInfo.InvariantCulture`; the default `ToString()` loses precision, and `double` `"R"` fails to parse back for up to about 90 values per million.
- **Never format floats per frame**: every .NET float and double format calls the C runtime, 0.4-1.2 µs per call on the Mono x64 player runtime, and `TryFormat` saves only the allocation. Set such a label only on change; TextMeshPro's `SetText(format, …)` has its own formatting and makes no string.
- **Parsing is not exact in Mono and IL2CPP players**: `float.Parse`, `double.Parse` and `Utf8Parser` are not correctly rounded, `double.Parse` throws on overflow. Where exact values matter, or you compare float text with other tools: [float and double text](float-text.md).

## Enums as text

Keep `Enum.ToString`, `Enum.IsDefined` and `Enum.TryParse` out of per-frame code: they allocate and cost hundreds of ns per call. Use a `switch` that returns literals, a range test, a string `switch`, or a table filled at load. Conversions that run once (load, tooling) need none of this. Many enums, or generated methods: [enum text](enum-text.md).

## Parse text

- **Slices, not `Substring` or `Split`**: `int.Parse` and `TryParse` take a `ReadOnlySpan<char>`; pass `CultureInfo.InvariantCulture` for file and network text ([spans](spans.md)).
- **UTF-8 bytes** (files, network): parse them directly, without decoding to a string first: [parse and write text data](text-parsing.md).
- **`Regex`** is not for hot paths, and dangerous on player input without a timeout: [regex](regex.md).

## Logs

- Hot-path logs must be stripped at compile time in Release (`[Conditional("DEBUG")]`); otherwise string interpolation allocates in Release anyway. Unity 6.6 Development players compile scripts with `DEBUG` (the Manual says otherwise), so `[Conditional("DEBUG")]` strips only in non-development players and profiling a Development build still shows the log allocations. `if (log) Log($"{x}")` interpolates only when `log` is true; the trap is an interpolated argument to a `Log` that checks its level inside, because the interpolation runs before that check.
- How to write the log method, and what its symbol must be: [log calls](garbage.md#log-calls). Stack traces in release builds: [logging](logging.md).

## Open only if

- you build many strings that do not go into TextMeshPro, or use ZString: [string building](string-building.md)
- you read or write text data in bulk (protocols, large files) or search for many words: [text parsing](text-parsing.md)
- you save, load, compare or parse `float` or `double` as text: [float and double text](float-text.md)
- you convert enums to or from text often, or want generated methods: [enum text](enum-text.md)
- text changes with the language: [localization](localization.md)
- hundreds of damage numbers float over the enemies: [damage numbers](damage-numbers.md)
- you set up fonts and text objects: [TextMeshPro](textmeshpro.md), [UI Toolkit fonts](ui-toolkit-text.md)
