# Float and double text: save, load, format and parse exactly

For `float` and `double` values written to or read from text: save files, JSON, CSV, network text, hashes of text, exchange with servers and tools. **Backends**: the parsing and precision warnings below hold for Mono and IL2CPP. In the CoreCLR player every formatter's default text parsed back exactly (6000.7.1f1).

## Text that must parse back to the same value

- Text that must parse back to the same value uses `"G9"` (or `"R"`) for `float` and `"G17"` for `double`, always with `CultureInfo.InvariantCulture`; not double `"R"`, which failed to parse back for 3-4 per million doubles in ±1000 with Unity's own parser and about 90 per million with an exact parser (as other runtimes, tools and servers use), while `"G17"`, float `"R"` and `"G9"` never failed (Windows x64 Mono, IL2CPP Master and IL2CPP Release players printed byte-identical text).
- **Not the default `ToString()`** (G7 for `float`, G15 for `double`): it loses precision.
- **Do not diff or hash float text** against .NET Core 3.0+, Python or JavaScript output: Unity's `"R"` is not the shortest text ([numbers](../../numbers/text.md#float-and-double-text)).
- **Exact `double` text**: [Zmij.NET](https://github.com/nuskey8/Zmij.NET) 1.1.0 (MIT) `TryWrite` writes the shortest exact UTF-8 text: 79-102 ns and 0 B on IL2CPP, 6-27x faster than the .NET formatters, 1.7-2.5x faster on CoreCLR. For a fixed number of decimals a hand writer is 3-5x faster still. It writes `inf` and `-nan`, which Unity's IL2CPP parsers reject.

## Parsing

- **Unity's `double.Parse`, `float.Parse` and `Utf8Parser.TryParse(double)` are not correctly rounded** (halfway cases go wrong; [numbers](../../numbers/text.md#float-and-double-text)); `double.Parse` throws on overflow and parses "-0" as +0; `Utf8JsonReader.GetDouble` inherits the `Utf8Parser` errors.
- **For exact float text**: csFastFloat 4.1.6 (netstandard2.0, MIT, an added dependency) loads on Unity's Mono, was exact, allocates nothing and parsed at least 1.2x faster (Mono x64 player runtime; not tried on IL2CPP).

## Formatting without garbage

- **Never format floats per frame**: every float and double format calls the C runtime (`_ecvt_s` in Windows players, `snprintf` and a re-parse elsewhere), 0.4-1.2 µs per call on the Mono x64 player runtime, and `TryFormat` saves only the allocation.
- `float.TryFormat` into a `Span<char>` with `"G9"` and `CultureInfo.InvariantCulture` allocated 0 B; `double.TryFormat` too (IL2CPP, CoreCLR).
- **`Utf8Formatter.TryFormat`** is allocation-free only for integers and `DateTime`; for `float` and `double` it allocates temporary strings, 52-72 B per call on Mono and 80-111 B per `double` on IL2CPP.
