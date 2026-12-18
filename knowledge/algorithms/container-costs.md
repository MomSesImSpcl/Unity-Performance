## §5 Container cost quick reference per language (hot-path landmines)

| Language | Cheap | Expensive (use with care or not at all on hot paths) |
|------|------|---------------------|
| C# | Arrays, pre-allocated `List<T>`, `Span<T>`, struct enumerators | LINQ chains, `foreach` over an interface-typed collection (enumerator boxing), building a temporary `Dictionary`, string concatenation |
| C#, Unity Collections (Windows x64 Release players, no safety checks) | Managed indexed reads of `NativeList<int>` and `UnsafeList<int>` (2.2-3.7x faster than `List<int>` on Mono, 5.5x on IL2CPP Master); in Burst jobs `NativeList`, `UnsafeList` and `NativeArray` reads are equal | `NativeList.Add` from managed code (16-31% slower than `List.Add`); the `NativeList` wrapper in managed code, which `UnsafeList` avoids: index reads 1.29 against 0.776 ns per element on Mono (equal on IL2CPP Master), `Add` 2.86 against 0.854 ns on IL2CPP Master |
| Go | Pre-allocated slices, arrays, iteration by value | Frequent `map` insert/delete (no shrink), `append` without cap, interface boxing that escapes, `fmt.Sprintf` |
| C++ | `vector` with reserve, `array`, `string_view`, `span` | `std::map` / `list` (scattered nodes), `unordered_map` with the default hash on hot paths, `shared_ptr` copies (atomic refcount), temporary `std::string` |
| Java | Primitive arrays, pre-allocated `ArrayList` | Autoboxing collections (`List<Integer>`), Stream chains, `HashMap` resizing frequently, string `+` in a loop |
| Lua | Reused tables, contiguous indices in the array part, `table.concat` | Creating tables/closures within a frame, string `..` in a loop, `pairs` over an array (use `ipairs` or a numeric for), `table.insert(t,1,v)` |
