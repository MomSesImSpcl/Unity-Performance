# Numbers: strings, comparison, float text, enum text

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Unity 6.6 Windows x64 players, i7-5930K.

## Building a string

Rule: [string building](../knowledge/coding/string-building.md).

- Building a string, 6000.7.1f1 players: on IL2CPP ZString's `CreateStringBuilder(true)` allocates nothing beyond the string, also with one decimal, and for integers beats a cached `StringBuilder`, whose `Append(int)` allocates (log line with 4 integers: 298 against 434 ns); on CoreCLR both take 70 ns and the same bytes. `string.Create` or hand span code is faster on both (171 / 52 ns).

## Culture against ordinal

Rule: [compare and search strings](../knowledge/coding/text.md#compare-and-search-strings).

- 23-char ASCII strings in Unity 6.6 Windows x64 players (Mono / IL2CPP, i7-5930K), culture against ordinal: `Compare` 735 / 626 against 16 / 7.9 ns, `StartsWith` 347 / 284 against 35 / 3.9 ns, `EndsWith` 2,585 / 1,764 against 34 / 6.5 ns, `IndexOf(string)` 145 / 124 against 42 / 25 ns, `Array.Sort` of 1,000 words 5.5 / 4.75 against 0.23 / 0.11 ms: 3.4-76x on Mono, 5-270x on IL2CPP.
- Ordinal equality is not cheap on Mono: `==` took 49 / 93 / 253 / 370 ns for equal-length strings of 9 / 23 / 65 / 100 chars against 12 / 16 / 22 / 29 ns for `a.Length == b.Length && string.CompareOrdinal(a, b) == 0`; on IL2CPP `==` is already fast (2.5-15 ns) and that form is slower up to 23 chars, so use it on Mono only.
- `OrdinalIgnoreCase` beats lowercasing then comparing: 64-key dictionary, upper-case queries, 465 / 254 ns and 0 B per lookup with the `OrdinalIgnoreCase` comparer against 561 / 260 ns and 79 B for `ToLowerInvariant()` plus an ordinal dictionary; a hand ASCII-folding comparer took 114 / 92 ns.

## Many substrings

Rule: [search for many substrings](../knowledge/coding/text-parsing.md#search-for-many-substrings).

- Build an Aho-Corasick automaton once in flat arrays (`int[] next` indexed `state * alphabet + symbol`), one load per character: 9-17 µs per 4 KB scan of lowercase words at 4 to 100 needles, faster than one `IndexOf` per needle from 4 on IL2CPP Master and about 16 on Mono (Windows x64 players, i7-5930K). From about 16 needles, never run one full search per needle: use the automaton or, if none is wanted and their first characters are rare in the text, a first-character prefilter (2.6-3.4x faster than `IndexOf` per needle, slower at 4; at best 4% faster than the automaton on Mono, 1.2-1.5x slower on IL2CPP).

## Float and double text

Rule: [float and double text](../knowledge/coding/float-text.md).

- **Parsing**: Unity's `double.Parse`, `float.Parse` and `Utf8Parser.TryParse(double)` are not correctly rounded (up to 9,765 of 20,000 halfway cases wrong); `double.Parse` throws on overflow and parses "-0" as +0; `Utf8JsonReader.GetDouble` inherits the `Utf8Parser` errors. For exact float text, csFastFloat 4.1.6 (netstandard2.0, MIT, an added dependency) loads on Unity's Mono, was exact, allocates nothing and parsed 1.2-3.5x faster (Mono x64 player runtime, i7-5930K; not tried on IL2CPP).
- **Formatting allocations**: Unity's `Utf8Formatter.TryFormat` is allocation-free only for integers and `DateTime`; for `float` and `double` it allocates temporary strings, 52-72 B per call on Mono and 80-111 B per `double` on IL2CPP.
- Unity's `"R"` is not the shortest text either: on x64 Mono, double `"R"` printed 17 digits where 16 suffice for 39-57% of values and float `"R"` 9 where 8 suffice for 49-58% (IL2CPP runs the same class-library code, not run), so do not diff or hash float text against .NET Core 3.0+, Python or JavaScript output. Every float and double format calls the C runtime (`_ecvt_s` in Windows players, `snprintf` and a re-parse elsewhere), 0.4-1.2 µs per call on the Mono x64 player runtime, and `TryFormat` saves only the allocation: never format floats per frame.

## Enum text

Rule: [enum text](../knowledge/coding/enum-text.md).

- For an 8-member enum in Windows x64 players (Mono / IL2CPP): `ToString` 639 / 457 ns and 63 / 32 B per call, `IsDefined` 752 / 789 ns and 64 B (CoreCLR player, another enum: 15 ns, with garbage), `TryParse` 841 / 535 ns and 111 / 112 B, against 1.4-32 ns and 0 B for a `switch` returning literals, a range test or a string `switch`.
- The generated methods cost 0 B in Windows x64 players (Mono / IL2CPP): `ToStringFast` 4.3 / 3.3 ns against 3.5 / 3.3 ns for a hand `switch`, `IsDefined` 1.4-1.9x a range test, `TryParse(string)` 2.1x / 3.6x a hand string `switch` (it compares member names one by one) and 12-24x faster than `Enum.TryParse`.
