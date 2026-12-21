# Localization: built-in modules, bindings, Smart Strings

UI Toolkit fonts and text: [UI Toolkit text and art](ui-toolkit-text-localization.md).

## Built-in Localization Runtime and Smart Strings modules

- On by default in new 6.7 projects (namespaces `Unity.Localization`, `Unity.SmartStrings`); the Localization package 2.0 only adds import/export and an Addressables content source. Unused, they cost 0 B in IL2CPP and Web players (6000.7.1f1, empty scene: the linker drops unreferenced modules).
- Content source per table collection: **Direct references** load with the settings asset (all content in memory); **Resources folder** ships everything under `Resources`, disabled locales too; **Data files** (JSON in `StreamingAssets`) are read on first use (a web request on Android and Web). Preferred Loading Asynchronous (default) defers event-driven updates; Synchronous blocks on loads. Defer initialization and `await LocalizationSettings.InitializeAsync()` behind a splash screen.

- Bind instead of setting text by hand: `label.SetBinding("text", localizedString)`; textures: `element.SetBinding("style.backgroundImage", localizedTexture)`. Bindings set in UI Builder (UXML) update on locale change with no code.
- Extra work on a locale change: subscribe to `LocalizationSettings.SelectedLocaleChanged` in `OnEnable`, unsubscribe in `OnDisable`.
- Plurals, conditions, lists: Smart Strings (`plural`, `choose` formatters), not `string.Format` branches; plural rules differ per language. Parse a template once (`formatter.Parser.ParseFormat`, dispose the `Format` when done) instead of `Smart.Format` per call; `FormatInto` or `AppendSmart` writes into a `StringBuilder` without a result string. One formatter per thread. Per-frame counters still follow the per-frame string rules.
- Rebuilding choices on a locale change (a `DropdownField`): set the selection with `SetValueWithoutNotify`.
- Translations vary in length: flexible (flexbox, auto-size) containers, not fixed widths.
