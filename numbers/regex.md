# Numbers: Regex

Measurements behind the rules, for doubts about a rule. You do not need them to apply it.

## Compiled patterns

The environment variable is `MONO_REGEX_COMPILED_ENABLE`.

- Mono players and the Editor compile only when that environment variable is set; without it matching takes the interpreter's time (Mono player 2,663 against 2,696 ns).
- With it, construction cost 210 µs and 38 KB per instance (43.7 µs and 7.8 KB without) and matching was 1.5x faster (Windows x64 players, i7-5930K).
