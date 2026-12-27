# Numbers: native calls

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Windows x64 Mono and IL2CPP Master players (6000.6.11f1).

## Cost per call

Rule: [call cost](../knowledge/coding/native-plugins.md#call-cost).

- In ns per call, Mono / IL2CPP Master: non-inlined managed call 1.67 / 1.38, `[DllImport]` of a trivial C function 5.57 / 2.65, `delegate* unmanaged[Cdecl]` 5.63 / 1.65; `[DllImport("__Internal")]` to an IL2CPP C++ source plug-in 0.55 (inlined by MSVC link-time code generation).
