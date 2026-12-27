# Container costs in Go, C++, Java and Lua

What is cheap and what is expensive on hot paths, per language. C#: [find, store and order things](../coding/lookups.md#what-containers-cost-in-c). Which structure fits which access: [the table there](../coding/lookups.md#which-structure-by-access-pattern) holds for every language. Always pre-allocate a predictable capacity: `make([]T,0,cap)`, `reserve(cap)`, `new ArrayList<>(cap)`, a reused Lua table.

| Language | Cheap | Expensive (use with care or not at all on hot paths) |
|------|------|---------------------|
| Go | Pre-allocated slices, arrays, iteration by value | Frequent `map` insert/delete (no shrink), `append` without cap, interface boxing that escapes, `fmt.Sprintf` |
| C++ | `vector` with reserve, `array`, `string_view`, `span` | `std::map` / `list` (scattered nodes), `unordered_map` with the default hash on hot paths, `shared_ptr` copies (atomic refcount), temporary `std::string` |
| Java | Primitive arrays, pre-allocated `ArrayList` | Autoboxing collections (`List<Integer>`), Stream chains, `HashMap` resizing frequently, string `+` in a loop |
| Lua | Reused tables, contiguous indices in the array part, `table.concat` | Creating tables/closures within a frame, string `..` in a loop, `pairs` over an array (use `ipairs` or a numeric for), `table.insert(t,1,v)` |
