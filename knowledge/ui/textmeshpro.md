## 5. TextMeshPro

- **Allocation-free text updates**: `tmp.SetText("HP {0}/{1}", hp, maxHp)` (TMP's built-in formatting produces no string); never use `"" + n` for numbers-only changes.
- For rapidly changing numbers (damage, gold counters), maintain a `char[]` and use `SetCharArray`, or add a dirty check with rate limiting (refreshing every 0.1 s is visually indistinguishable).
- Font atlases: a Dynamic font repeatedly repacks its atlas when there are many rare glyphs, causing stutter. For Chinese projects, **pre-bake a static atlas of common characters plus a dynamic fallback font**. Size the atlas to need (a 4096-and-up Chinese atlas costs meaningful memory — monitor it in the Memory Profiler).
- `enableWordWrapping` and Auto Size add layout cost; turn them off in list cells wherever you can (Auto Size binary-searches the font size and is especially expensive).
- Outline, Underlay, and similar material effects add vertex and pixel cost. Have many small texts share one material preset, and avoid changing material properties per text (which instantiates a material and breaks batching).
