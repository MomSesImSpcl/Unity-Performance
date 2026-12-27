# Struct copies in hot loops: `ref` elements, operators, return values, store forwarding

For structs that hot loops read, update, sum or return. When to pass by `in`: [data layout](data-layout.md#pass-read-and-change-structs-without-copies). The timed figures are from Windows x64 players ([numbers](../../numbers/struct-copies.md)).

## Elements of arrays and lists

- Read and update through `ref var e = ref arr[i]` or `foreach (ref readonly var e in span)`; `foreach` over an array and the `List<T>` indexer and `foreach` hand out element copies.
- **Mono**: with 32-byte structs copies cost 1.6-1.8x a `ref` loop for reads and 4.2x for updates.
- **IL2CPP**: a copying array `foreach` cost no more than a `ref` loop in Master and Release (in Master it loads only the fields it reads), while copy-modify-write-back cost 1.45x a `ref` update and a `List<T>` get-modify-set 2.4x in Master and 13x in Release.

## Operators on large structs

- Accumulate in place with a mutating instance method (`a.Add(in b)`) instead of `a = a + b`. In a sum over a struct array into a local the operator cost this many times the instance form (none allocated; IL2CPP Release not timed):

  | Struct size | Mono | IL2CPP Master |
  | --- | --- | --- |
  | 32 B | 3.6x | 1.0x |
  | 64 B | 4.4x | 2.8x |
  | 128 B | 12x | 1.6x |

- Not a static `Add(ref a, in b)`: it was 1.2-1.6x slower than the instance form at 64-128 B on both backends.
- C# 14's user-defined `+=` does this by itself but is unavailable at C# 9.

## Returning structs

The rule, from [data layout](data-layout.md#pass-read-and-change-structs-without-copies): pass the destination by `ref` or `out`, or let the method inline. What happens without it, in calls that do not inline:

- **IL2CPP on Windows x64** (MSVC, Master and Release): a struct over 8 B, `float3` and `float4` included, is written field by field into a hidden buffer that the caller reads back with wider loads, which x64 store forwarding cannot serve, so the load waits for the stores to commit (read in the machine code, not timed). An 8 B struct returns in a register.
- **Burst** does the same only above 16 B, so return at most 16 B there: a non-inlined 24 B return cost 3.7x a `ref` destination.
- **Apple ARM64** cores serve such a wide load from the narrower stores without that wait, but mixed store and load sizes can make them hold loads back; the cost there is not measured, so `ref` or `out` stays the portable default.

## Narrow writes, wide reads

The same pattern, several narrow writes and then one wider read of the same bytes, which makes the read wait on x64, also comes from other code:

- a `stackalloc` buffer filled per element and read as one wider struct;
- an explicit-layout union written as two `int` and read as a `long`.

A local filled per field or by its constructor is written straight to its destination. Mono copies structs with 4-byte fields one field at a time and shows this pattern only for an 8 B return and the union.
