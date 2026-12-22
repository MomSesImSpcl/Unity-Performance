## GCHandle and weak lookups

Part of the [allocation checklist](managed-allocation-checklist.md).

- **`GCHandle` and weak references** (Mono x64 player runtime and Windows x64 IL2CPP players; Burst and ARM64 not measured): a strong (Normal or Pinned) `GCHandle.Target` is an inline load or store with no lock on both backends (get about 1.5 ns on Mono, 1.4-1.6 ns on IL2CPP; set 2.1 and 3.0 ns, under Incremental GC 15.5 and 9.8 ns). Weak handles take a lock: in Windows x64 players weak get cost 65-66 ns on Mono and 35-38 ns on IL2CPP, weak set 101-125 and 121-125 ns, `WeakReference.Target` 67-68 and 36-37 ns. `ConditionalWeakTable` locks on every lookup (a hit 48 ns on Mono, 105 ns on IL2CPP, against about 24 ns for a `Dictionary`).
- **Pinning** (6.7): `UnsafeUtility.PinGCArrayAndGetDataAddress`, `PinGCObjectAndGetAddress` and `ReleaseGCObject` are `[Obsolete]`: on Mono and IL2CPP they still work (CS0618 warning), in the CoreCLR player both pin methods throw `NotSupportedException`, also when a package calls them. Pin with `GCHandle.Alloc(obj, GCHandleType.Pinned)`, `AddrOfPinnedObject()` and `Free()`, or with `fixed`; the cost against the old calls is not measured.
