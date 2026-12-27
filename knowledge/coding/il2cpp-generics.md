# IL2CPP generics: depth limit, nested generic virtual calls, code size

For deeply nested generic types (struct pipelines, decorators, LINQ replacements), serializers that dispatch nested values, and generic libraries used at many call sites. The basic rules (specialized and shared code, fallback, generic virtual calls): [generics on IL2CPP](build-runtime.md#generics-on-il2cpp).

## Depth limit

- **Depth limit**: under OptimizeSpeed, IL2CPP silently compiles generic types nested more than 6 levels deep as fully shared code, with no warning, and the Editor never raises the limit; an 8-level struct pipeline ran 3-6 times slower than on Mono. Depth is 1 plus the deepest generic argument, and a generic method counts its own instantiation, so the terminal call of a chain whose type is 6 deep already runs shared. Builds stay correct up to depth 64. `--maximum-recursive-generic-depth=N` through `PlayerSettings.SetAdditionalIl2CppArgs` (experimental, project-wide) specializes depths below N.
- **Specialized levels**: a generic virtual or generic interface method that wraps its argument and dispatches again gets specialized code for only `--generic-virtual-method-iterations` levels (default 1: only the outermost call site's instantiation); deeper levels run fully shared code without warning or error (6.6 OptimizeSpeed). The option adds one level per pass, up to the depth limit.

## Code Generation setting

- **IL2CPP Code Generation** = Optimize for code size and build time (`OptimizeSize`): generates only the fully shareable version. Smaller build and faster compile, slower runtime.

## Code size

- **Cross product**: IL2CPP emits every instantiation of a generic method declared on an interface for every type that implements it, so a library whose interfaces declare generic methods and are implemented by many structs grows `GameAssembly.dll` with the square of its call sites (Cistern.ValueLinq 0.0.11: 6.1 MB at 8 sites, 17.1 MB at 40), while `--generics-option=EnableFullSharing` (OptimizeSize) made it linear (run-time cost not measured; [numbers](../../numbers/il2cpp.md#generic-code-size)). Review rule: search a library's IL for generic methods on interfaces and build it at two or three call-site counts before adopting it.
- **Per call site**: without that cross product each pipeline over its own value types still adds its own instantiations. A `Where`/`Select`/`Sum` site over its own struct added about 0.9 KB as a hand loop, 2 KB with LinqFaster, 3.9 KB with LinqAF, 6 KB with ZLinq and 13-14 KB with System.Linq (Unity 6.6, Windows x64 IL2CPP Release); with a distinct struct result type per site ZLinq took about 16 KB and System.Linq 28 KB, and in Master the System.Linq and ZLinq sites were 0.8-2.8 KB larger ([numbers](../../numbers/il2cpp.md#generic-code-size)). Count result types as well as element and functor types.
