### IL2CPP only: explicit stripping with Il2CppSetOption (Unity's extreme move)

```csharp
using Unity.IL2CPP.CompilerServices;   // requires copying Il2CppSetOptionAttribute.cs from the IL2CPP install directory into the project (the officially documented approach)

[Il2CppSetOption(Option.NullChecks, false)]          // strip automatic null checks
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]   // strip array bounds checks
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public static class HotMath
{
    // Only put hot functions here whose indices and references are already proven safe externally
}
```

**Discipline**: apply it only to narrow hotspots (method or class level, never globally); every index and reference inside a stripped method must be guaranteed externally, because going out of bounds now corrupts memory instead of throwing. For numeric heavy lifting, prefer Burst (which brings its own aggressive optimization); Il2CppSetOption is for managed hot paths Burst can't reach.
