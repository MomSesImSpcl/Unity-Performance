# Numbers: GCHandle, weak references, pinning

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Windows x64 players; Unity version and CPU where stated. Rules: [GCHandle](../knowledge/coding/gchandle.md).

## Handles and weak references

- **`GCHandle` and weak references** (Mono x64 player runtime and Windows x64 IL2CPP players; Burst and ARM64 not measured): a strong (Normal or Pinned) `GCHandle.Target` is an inline load or store with no lock on both backends (get about 1.5 ns on Mono, 1.4-1.6 ns on IL2CPP; set 2.1 and 3.0 ns, under Incremental GC 15.5 and 9.8 ns).
- Weak handles take a lock: in Windows x64 players weak get cost 65-66 ns on Mono and 35-38 ns on IL2CPP, weak set 101-125 and 121-125 ns, `WeakReference.Target` 67-68 and 36-37 ns.
- `ConditionalWeakTable` locks on every lookup (a hit 61 ns on Mono and 111 ns on IL2CPP, against 37 and 24 ns for a `Dictionary`; 6000.7.1f1, i7-5930K).

## Pinning

- A pinned handle (alloc, address, free) of a 1,024-int array cost 86-113 ns on Mono and IL2CPP, where the old calls cost 59-102 ns, and 39 ns in the CoreCLR player; `fixed` cost about 1 ns on every backend (6000.7.1f1 release players, CoreCLR stripping Disabled, i7-5930K).
