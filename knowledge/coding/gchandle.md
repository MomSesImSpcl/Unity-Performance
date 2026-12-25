# GCHandle, pinning, WeakReference and ConditionalWeakTable

For native plugins and unsafe code that need the address of a managed object, and for caches and lookups that must not keep objects alive. Costs in Mono x64 and Windows x64 IL2CPP players; Burst and ARM64 not measured ([numbers](../../numbers/gchandle.md)).

## Handles and weak references

- **Strong handles** (Normal or Pinned): `GCHandle.Target` is an inline load or store with no lock on both backends: a get costs 1-2 ns; a set is dearer, above all under Incremental GC (10-16 ns).
- **Weak handles take a lock**: a weak get costs at least 20x a strong one, a weak set over 100 ns; `WeakReference.Target` costs about the same as a weak get.
- **`ConditionalWeakTable`** locks on every lookup: a hit costs about 1.6x a `Dictionary` hit on Mono and 4.6x on IL2CPP.

## Pinning

- **Pinning** (6.7): `UnsafeUtility.PinGCArrayAndGetDataAddress`, `PinGCObjectAndGetAddress` and `ReleaseGCObject` are `[Obsolete]`: on Mono and IL2CPP they still work (CS0618 warning), in the CoreCLR player both pin methods throw `NotSupportedException`, also when a package calls them. Pin with `GCHandle.Alloc(obj, GCHandleType.Pinned)`, `AddrOfPinnedObject()` and `Free()`, or with `fixed`.
- **Which one**: `fixed` cost about 1 ns on every backend; a pinned handle (alloc, address, free) cost 86-113 ns on Mono and IL2CPP and 39 ns in the CoreCLR player ([numbers](../../numbers/gchandle.md#pinning)). So use `fixed` where the pointer is needed only inside one method.
