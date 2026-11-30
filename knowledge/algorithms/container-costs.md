## §5 Container cost quick reference per language (hot-path landmines)

| Language | Cheap | Expensive (use with care or not at all on hot paths) |
|------|------|---------------------|
| C# | Arrays, pre-allocated `List<T>`, `Span<T>`, struct enumerators | LINQ chains, `foreach` over an interface-typed collection (enumerator boxing), building a temporary `Dictionary`, string concatenation |
| Go | Pre-allocated slices, arrays, iteration by value | Frequent `map` insert/delete (no shrink), `append` without cap, interface boxing that escapes, `fmt.Sprintf` |
| C++ | `vector` with reserve, `array`, `string_view`, `span` | `std::map` / `list` (scattered nodes), `unordered_map` with the default hash on hot paths, `shared_ptr` copies (atomic refcount), temporary `std::string` |
| Java | Primitive arrays, pre-allocated `ArrayList` | Autoboxing collections (`List<Integer>`), Stream chains, `HashMap` resizing frequently, string `+` in a loop |
| Lua | Reused tables, contiguous indices in the array part, `table.concat` | Creating tables/closures within a frame, string `..` in a loop, `pairs` over an array (use `ipairs` or a numeric for), `table.insert(t,1,v)` |
