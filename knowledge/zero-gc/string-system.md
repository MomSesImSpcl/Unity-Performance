## §4 The string system (the single largest source of GC)

Solve it in layers, with the goal that **no new string is produced at runtime**:

1. **Invariant text**: pre-generate all of it (instantiated once at load time from config and localization tables).
2. **Numeric text**: build a cache table at startup, e.g. `string[] numberCache = ["0".."9999"]` (damage, gold, countdowns look it up directly); values outside that range go through TMP's built-in formatting `SetText("{0}", n)` or `char[]` + `SetCharArray`.
3. **Composed text** (name + level, and so on): a template plus ZString writing into a pooled buffer, with a dirty check on the UI side (an unchanged value doesn't rebuild).
4. **Logging**: hot-path logs must be stripped at compile time in Release (`[Conditional("DEBUG")]`); otherwise string interpolation allocates in Release anyway — `if (log) Log($"{x}")` is not enough, because the interpolation runs before the check.
5. **String comparison and keys**: hot-path string keys are always converted to IDs (hashed or table-mapped to int at startup); runtime string matching on protocol field names is banned.
