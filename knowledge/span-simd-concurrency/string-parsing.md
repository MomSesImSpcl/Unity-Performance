## 5. Extreme string handling and parsing (high-frequency IO / protocol scenarios)

- Use `ReadOnlySpan<char>` / `Utf8Parser` end to end (parsing bytes directly, avoiding an Encoding round trip); on .NET 8+ you can use `ISpanParsable<T>`.
- On the output side: write directly into a buffer with `IBufferWriter<byte>` + `Utf8Formatter`. Interpolated strings have a handler optimization in .NET 6+, but hot paths should still prefer TryFormat into a pooled buffer.
- Always compare with `StringComparison.Ordinal` (the default culture-sensitive comparison is an order of magnitude slower); `OrdinalIgnoreCase` beats lowercasing then comparing (which allocates).
- For masses of small strings, consider an interning table or converting `string` to an `int` ID (hash once, compare ints everywhere).
