# C# code-level optimization: zero GC on hot paths


Hot path, defined: code that runs every frame or at high frequency — Update/LateUpdate/FixedUpdate, coroutine loop bodies, UI refresh, network send/receive, and object spawn/destroy peaks. **The target in these places is GC Alloc = 0 B/frame.** Non-hot paths (initialization, low-frequency callbacks) needn't be held to this standard; readability comes first there.

## 1. Complete inventory of GC allocation sources (identify them one by one)

### 1. Boxing

Happens when a value type converts to object or an interface reference — the most insidious allocation source:

```csharp
// ✗ Common ways to box
object o = 42;                          // explicit
string s = "hp:" + 10;                  // int boxed, then ToString
Debug.Log(someInt);                     // the parameter is object
enumDict[MyEnum.A] = 1;                 // on old Mono runtimes the default comparer for enum keys boxes
// a struct instance calling a non-overridden Equals/GetHashCode → allocates on the ValueType base path, except IL2CPP's GetHashCode on all-int fields (GetHashCode: Mono 32 B, IL2CPP 0 B; with a long field Mono 112 B, IL2CPP 80 B)
IEnumerable ie = someList;              // List<T> converted to a non-generic interface

// ✓ Fixes
// Generic APIs / concrete types; use a cache or StringBuilder for strings;
// Enum dictionary keys: on modern .NET 4.x / IL2CPP runtimes EqualityComparer<TEnum>.Default
// no longer boxes, but on legacy projects supply a custom IEqualityComparer<TEnum>
// (comparing via an int cast).
```
