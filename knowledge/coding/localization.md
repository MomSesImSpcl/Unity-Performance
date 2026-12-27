# Localization: translated text, locale change, plurals (Smart Strings), string tables

For text and images that change with the language, in uGUI and UI Toolkit. Building other text without garbage: [text](text.md).

## Modules, tables and loading

- On by default in new 6.7 projects (namespaces `Unity.Localization`, `Unity.SmartStrings`); the Localization package 2.0 only adds import/export and an Addressables content source. Unused, they cost 0 B in IL2CPP and Web players (6000.7.1f1, empty scene: the linker drops unreferenced modules).
- Content source per table collection: **Direct references** load with the settings asset (all content in memory); **Resources folder** ships everything under `Resources`, disabled locales too; **Data files** (JSON in `StreamingAssets`) are read on first use (a web request on Android and Web). Preferred Loading Asynchronous (default) defers event-driven updates; Synchronous blocks on loads. Defer initialization and `await LocalizationSettings.InitializeAsync()` behind a splash screen.

## Show translated text

- Extra work on a locale change: subscribe to `LocalizationSettings.SelectedLocaleChanged` in `OnEnable`, unsubscribe in `OnDisable`.
- Translations vary in length: flexible (auto-size, in UI Toolkit also flexbox) containers, not fixed widths.

In UI Toolkit:

- Bind instead of setting text by hand: `label.SetBinding("text", localizedString)`; textures: `element.SetBinding("style.backgroundImage", localizedTexture)`. Bindings set in UI Builder (UXML) update on locale change with no code.
- Rebuilding choices on a locale change (a `DropdownField`): set the selection with `SetValueWithoutNotify`.

## Plurals, conditions and lists: Smart Strings

- Plurals, conditions, lists: Smart Strings (`plural`, `choose` formatters), not `string.Format` branches; plural rules differ per language.
- **Not per frame**: use Smart Strings only where their features are needed. Text that changes every frame stays on `TryFormat` or, in TextMeshPro, `SetText`; `string.Format` allocates too (64 B per call in the test) ([text](text.md#show-numbers-and-composed-text)). One `Smart.Format` call took about 12x the time of `string.Format` on IL2CPP and 18x on Mono, and allocated 850 B against 64 B ([numbers](../../numbers/ui.md#smart-strings)).
- Parse a template once (`formatter.Parser.ParseFormat`, dispose the `Format` when done) instead of `Smart.Format` per call; `FormatInto` (reused `StringOutput`) or `AppendSmart` (`StringBuilder`) skip the result string. Parsing once saves 10-25% of the time, `FormatInto` about 30% of the time and 55% of the bytes. `FormatInto` still allocated 379 B per call and `AppendSmart` 441 B.
- One formatter per thread.
