# Build settings: backend, Master, LTO, managed stripping, `link.xml`, compile time

For Player Settings, build scripts and linker files. Assembly definitions: [project structure](project-structure.md#assembly-definitions-when-to-split-and-which-way-references-point). What each backend means for the code: [IL2CPP, Mono, CoreCLR](build-runtime.md). Burst: [Burst build settings](burst-build-settings.md).

## Backend and C++ configuration

- **Release builds**: IL2CPP on mobile, C++ Compiler Configuration Master, IL2CPP Code Generation = OptimizeSpeed, the default ([OptimizeSize](il2cpp-generics.md#code-generation-setting) is slower at run time).
- **Mono for local iteration, IL2CPP for release**: IL2CPP converts IL to C++ and builds slower. Developers may build Mono locally and leave IL2CPP to build machines and release candidates; profile and accept on IL2CPP builds, since Mono numbers don't carry over.
- **LTO per target (6000.6.11f1 Master builds)**: Android ThinLTO by default (`-O2 -flto=thin`; its IL2CPP LTO Mode setting is documented only for Linux), Linux full, macOS always full, iOS none, Windows MSVC `/LTCG`. The mode decides inlining and noreturn inference across generated .cpp files (other assemblies, shared generics).

## Managed stripping and linker files

- **Code stripping** (Managed Stripping Level = High) shrinks the managed part of the build; pair it with `[Preserve]` / link.xml to keep types used via reflection. In a small Windows x64 project (6000.7.1f1) High against Minimal made the IL2CPP Release player 2.4% and the Mono player 0.77% smaller and shortened a clean IL2CPP Release build by about 6%, although the Manual says High builds longest (IL2CPP Master, incremental builds and larger projects not measured); it gave no measurable start-up gain in a smaller 6000.6.11f1 project's IL2CPP Master player (larger projects and devices not measured; [numbers](../../numbers/il2cpp.md#stripping-level-high)).
- Before you raise the level, check code that only reflection reaches and attributes that are read at run time and derive from a class named `PreserveAttribute`: [rules](build-runtime.md#types-and-members-that-only-reflection-reaches).
- **Linker files (Unity 6.7)**: UnityLinker also finds `link.substitutions.xml` and `link.attributes.xml` the way it finds `link.xml` (under `Assets`, any number; ILLink formats). A substitution stubs a method (`body="stub"` returns `value` or the default, `body="remove"` throws) or fixes a static field's value; code only the old body reached can then be stripped, so stubbing a feature check such as `IsFeatureEnabled()` to `false` drops the branch it guards. Substitutions apply only to assemblies the linker strips: at Minimal, project code is not stripped. A wrong stub changes behaviour silently (`stub`) or throws (`remove`). `link.attributes.xml` applies .NET linker attributes such as `DynamicDependency` to code you cannot edit, like precompiled DLLs; it ignores `[Preserve]` and `[RequireImplementors]` (use `link.xml`). Size saved: not measured.
- **Web without built-in modules**: with an empty package manifest the linker removes, even at Minimal, a `UnityEngine.ContentLoadModule` method that native code calls; the player halts at start (`Unable to find method ProcessResults`, `RuntimeError: null function`). Preserve that assembly in `link.xml` (6000.7.1f1).
- **CoreCLR player**: Medium also strips the shipped `System.Private.CoreLib.dll`, which loses its ReadyToRun precompiled code: a smaller player, but more methods are JIT-compiled at run time ([details](coreclr-player.md#stripping)).

## Script compile time: assembly definitions

**Assembly definitions (`.asmdef`) cut script compile time**: a change recompiles only its assembly and the ones that reference it, instead of the whole default assembly. When a split is worth it, which way references point and where Editor code goes: [project structure](project-structure.md#assembly-definitions-when-to-split-and-which-way-references-point).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/script-compilation/managed-code-stripping/preserving, https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/script-compilation/managed-code-stripping/xml-formatting
