# Text parsing: read and write text data in bulk, UTF-8 bytes, search for many words

For protocols, large text files, chat filters and other text read or written at high frequency. Figures from Unity 6.6 Windows x64 players. Slicing and parsing `char` spans: [spans](spans.md). Rules for all text: [text](text.md).

## Read

- Use `ReadOnlySpan<char>` / `Utf8Parser` end to end (parsing bytes directly, avoiding an Encoding round trip); `ISpanParsable<T>` (.NET 7+) does not exist in Unity 6.6 (CS0246).
- **A large file while the game runs: parse on a worker.** `Schedule()` the Burst job into a second array, ask `IsCompleted` once per frame, then `Complete()` and swap the arrays. For 262,144 numbers the main thread paid 0.35 ms, and the new values were there after about 5 ms; the same job with `.Run()` blocked one frame for 4.7 to 5.7 ms. `.Run()` fits a loading screen. Until the arrays are swapped, everybody reads the old data. A second load that arrives while the worker reads: remember it (only the newest) and start it when the first is done. Refused, it would leave the data of the wrong file in the game.
- In Unity the `float` and `double` parsers are not exact: [float and double text](float-text.md#parsing).

## Write

- On the output side: write directly into a buffer with `IBufferWriter<byte>` + `Utf8Formatter`. In Unity it is allocation-free only for integers and `DateTime`, not floats: [float and double text](float-text.md#formatting-without-garbage).
- Interpolated strings have a handler optimization in .NET 6+ (C# 10, so not in Unity 6.6, which compiles C# 9), but hot paths should still prefer TryFormat into a pooled buffer.

## Strings that repeat

- For masses of small strings, consider an interning table or converting `string` to an `int` ID (hash once, compare ints everywhere).
- `string.Intern` never frees its strings on either backend, its hits were no faster than a `Dictionary<string,string>` table on Mono and slower on IL2CPP, and on IL2CPP every call takes a lock: use your own table, which can be cleared, when strings come and go.

## Search for many substrings

Unity 6.6 has no `SearchValues`.

- **From about 16 needles, never run one full search per needle.** Build an Aho-Corasick automaton once in flat arrays (`int[] next` indexed `state * alphabet + symbol`), one load per character. It is faster than one `IndexOf` per needle from 4 needles on IL2CPP Master and about 16 on Mono ([numbers](../../numbers/text.md#many-substrings)).
- **Without an automaton**, if the first characters of the needles are rare in the text: a first-character prefilter, at least 2.6x faster than `IndexOf` per needle from about 16 needles, slower at 4. Against the automaton it is at best 4% faster on Mono and 1.2-1.5x slower on IL2CPP.
