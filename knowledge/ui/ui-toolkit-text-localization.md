# UI Toolkit text, art assets and localization

Localization tables, bindings and Smart Strings: [Localization](localization.md).

## Fonts and text

- uGUI (TextMeshPro) and UI Toolkit use separate font assets; create UI Toolkit ones with **Create > UI Toolkit > Text > Font Asset**.
- ASCII-only font: a 512×512 atlas with padding 5 is enough for most fonts; keep padding about 1:10 of the sampling size. Large character sets need a bigger atlas or several atlases; limit the character set to what the game shows. Font subsetting (Dynamic assets with a project font file) ships only the chosen characters; others fall back or render as missing, so not for player names or other user text.
- The default text generator (Advanced Text Generator) accepts no static font assets: convert them in the Font Asset Migration window (**Keep Atlas** avoids glyph rasterization at startup; **Drop Everything** rasterizes on demand). **Dynamic** assets ship the source font; **Dynamic OS** ones use the OS font, ship no file and use less memory (check the font exists on every target). Each fallback font adds a chain search for missing characters and draw calls: keep the most used characters in the main font asset.
- Different line metrics (line height, subscript position) for the same font: a **Font Asset Variant**, which reuses the original atlas instead of adding texture memory.
- Emoji: a **Color** font asset with atlas population mode **Dynamic OS** on the platform's emoji font, **Dynamic Data** Session Only (builds start with an empty atlas), often added to **Global Fallbacks** in Text Settings. No emoji font ships in the build.
- Inline icons: sprite assets packed into one atlas (fewer draw calls).
- Repeated formatting: a Text Style Sheet entry used with `<style="name">` instead of the same rich text tags everywhere.

## Art assets

- Sprites: Mesh Type **Tight** (the default) fits the mesh to opaque pixels and cuts overdraw.
- Render Textures shown in UI (mini-maps, character previews) are expensive: use sparingly and profile.
- SVG vector images are tessellated into polygons and UI Toolkit does not anti-alias them yet: prefer raster sprites. Author raster art at the highest target resolution and scale down, never up.
- Check atlas packing in the UI Toolkit Debugger's **Texture Atlas Viewer**.
