# Localization: built-in modules, bindings, Smart Strings

UI Toolkit fonts and text: [UI Toolkit text and art](ui-toolkit-text-localization.md).

## Built-in Localization Runtime and Smart Strings modules

- On by default in new 6.7 projects (namespaces `Unity.Localization`, `Unity.SmartStrings`); the Localization package 2.0 only adds import/export and an Addressables content source. Unused, they cost 0 B in IL2CPP and Web players (6000.7.1f1, empty scene: the linker drops unreferenced modules).
- Content source per table collection: **Direct references** load with the settings asset (all content in memory); **Resources folder** ships everything under `Resources`, disabled locales too; **Data files** (JSON in `StreamingAssets`) are read on first use (a web request on Android and Web). Preferred Loading Asynchronous (default) defers event-driven updates; Synchronous blocks on loads. Defer initialization and `await LocalizationSettings.InitializeAsync()` behind a splash screen.

- Bind instead of setting text by hand: `label.SetBinding("text", localizedString)`; textures: `element.SetBinding("style.backgroundImage", localizedTexture)`. Bindings set in UI Builder (UXML) update on locale change with no code.
- Extra work on a locale change: subscribe to `LocalizationSettings.SelectedLocaleChanged` in `OnEnable`, unsubscribe in `OnDisable`.
- Plurals, conditions, lists: Smart Strings (`plural`, `choose` formatters), not `string.Format` branches; plural rules differ per language. Parse a template once (`formatter.Parser.ParseFormat`, dispose the `Format` when done) instead of `Smart.Format` per call; `FormatInto` (reused `StringOutput`) or `AppendSmart` (`StringBuilder`) skip the result string. One formatter per thread. Measured (6000.7.1f1, i7-5930K, IL2CPP Release): `Smart.Format` cost 11.3 µs and 850 B per call against 0.91-0.94 µs and 64 B for `string.Format` (18x the time on Mono Release); parsing once saved 10-25% of the time, `FormatInto` about 30% of the time and 55% of the bytes but still allocated 379 B per call, `AppendSmart` 441 B. Use Smart Strings where their features are needed, never per frame: per-frame text stays on `string.Format`, `TryFormat` or `SetText`.
- Rebuilding choices on a locale change (a `DropdownField`): set the selection with `SetValueWithoutNotify`.
- Translations vary in length: flexible (flexbox, auto-size) containers, not fixed widths.
