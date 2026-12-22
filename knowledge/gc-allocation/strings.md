### 4. Strings

```csharp
// ✗ Per frame: text.text = "Gold: " + gold;  or $"Gold: {gold}"
// At C# 9, $"Gold: {gold}" lowers to String.Format and boxes gold (interpolated string handlers are C# 10)
// ✓ Fixes (pick by situation):
if (gold != _lastGold) { _lastGold = gold; _sb.Clear(); _sb.Append("Gold: ");
    Span<char> d = stackalloc char[11]; gold.TryFormat(d, out int n); _sb.Append(d.Slice(0, n)); label.SetText(_sb); }
// Not _sb.Append(gold): the numeric Append overloads call ToString (current culture) and allocate a string per call
// TMP-specific zero allocation: label.SetText("Gold: {0}", gold);  // no string; the arguments are float, so ints above 16,777,216 lose precision
/// Fastest into TMP: digits written into a cached char[], then label.SetText(ReadOnlySpan<char>)
// Strings that never reach TMP: ZString (Cysharp), allocation-free for integers only, see below
// == and string.Equals(a, b) are already ordinal; Compare, StartsWith, EndsWith and IndexOf(string) default to culture:
// pass StringComparison.Ordinal (culture costs 3.4-76x ordinal on Mono, 5-270x on IL2CPP; Windows x64 players)
// Mono only: a.Length == b.Length && string.CompareOrdinal(a, b) == 0 (12 / 22 ns at 9 / 65 chars against 49 / 253 for ==);
// on IL2CPP == is already fast (2.5-15 ns) and that form is slower up to 23 chars
```

ZString: the default `CreateStringBuilder()` rents 64 KB from `ArrayPool<char>.Shared`, which Unity's Mono trims at every GC, so it allocates again after each collection, per thread (IL2CPP players re-allocated it once in 10 forced collections and never in about 1,460 automatic ones); `CreateStringBuilder(true)` uses one thread-static buffer instead. Builders are mutable structs: a copy disposed twice returns one array twice, so use `using` and never pass one by value. Floats format through Unity's current-culture `ToString` (lossy `G7`/`G15`, 555-759 ns on Mono x64); the UTF-8 builder allocates two strings per float and throws `NotSupportedException` for `'G'` with a precision; custom structs box unless registered with `RegisterTryFormat`; enum format strings are ignored and `[Flags]` combinations allocate.
