# UI Toolkit text, art assets and localization

## Fonts and text

- uGUI (TextMeshPro) and UI Toolkit use separate font assets; create UI Toolkit ones with **Create > UI Toolkit > Text > Font Asset**.
- ASCII-only font: a 512×512 atlas with padding 5 is enough for most fonts; keep padding about 1:10 of the sampling size. Large character sets need a bigger atlas or several atlases; limit the character set to what the game shows.
- Different line metrics (line height, subscript position) for the same font: a **Font Asset Variant**, which reuses the original atlas instead of adding texture memory.
- Emoji: a **Color** font asset with atlas population mode **Dynamic OS** on the platform's emoji font, **Clean Dynamic Data On Build** enabled, often added to **Global Fallbacks** in Text Settings. No emoji font ships in the build.
- Inline icons: sprite assets packed into one atlas (fewer draw calls).
- Repeated formatting: a Text Style Sheet entry used with `<style="name">` instead of the same rich text tags everywhere.

## Art assets

- Sprites: Mesh Type **Tight** (the default) fits the mesh to opaque pixels and cuts overdraw.
- Render Textures shown in UI (mini-maps, character previews) are expensive: use sparingly and profile.
- SVG vector images are tessellated into polygons and UI Toolkit does not anti-alias them yet: prefer raster sprites. Author raster art at the highest target resolution and scale down, never up.
- Check atlas packing in the UI Toolkit Debugger's **Texture Atlas Viewer**.

## Localization (Localization package)

- Bind instead of setting text by hand: `label.SetBinding("text", localizedString)`; textures: `element.SetBinding("style.backgroundImage", localizedTexture)`. Bindings set in UI Builder (UXML) update on locale change with no code.
- Extra work on a locale change: subscribe to `LocalizationSettings.SelectedLocaleChanged` in `OnEnable`, unsubscribe in `OnDisable`.
- Plurals, conditions, lists: Smart Strings (`plural`, `choose` formatters), not `string.Format` branches; plural rules differ per language.
- Rebuilding choices on a locale change (a `DropdownField`): set the selection with `SetValueWithoutNotify`.
- Translations vary in length: flexible (flexbox, auto-size) containers, not fixed widths.
