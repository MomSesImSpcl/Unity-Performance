# UI Toolkit fonts: font assets, atlases, Chinese and other large character sets, fallbacks, emoji, inline icons, text styles

For fonts of `Label`s and other UI Toolkit text. Text on a `Canvas`: [TextMeshPro](textmeshpro.md). Translated text: [localization](localization.md).

- uGUI (TextMeshPro) and UI Toolkit use separate font assets; create UI Toolkit ones with **Create > UI Toolkit > Text > Font Asset**.
- ASCII-only font: a 512×512 atlas with padding 5 is enough for most fonts; keep padding about 1:10 of the sampling size. Large character sets need a bigger atlas or several atlases; limit the character set to what the game shows. Font subsetting (Dynamic assets with a project font file) ships only the chosen characters; others fall back or render as missing, so not for player names or other user text.
- The default text generator (Advanced Text Generator) accepts no static font assets: convert them in the Font Asset Migration window (**Keep Atlas** avoids glyph rasterization at startup; **Drop Everything** rasterizes on demand). **Dynamic** assets ship the source font; **Dynamic OS** ones use the OS font, ship no file and use less memory (check the font exists on every target). Each fallback font adds a chain search for missing characters and draw calls: keep the most used characters in the main font asset.
- Different line metrics (line height, subscript position) for the same font: a **Font Asset Variant**, which reuses the original atlas instead of adding texture memory.
- Emoji: a **Color** font asset with atlas population mode **Dynamic OS** on the platform's emoji font, **Dynamic Data** Session Only (builds start with an empty atlas), often added to **Global Fallbacks** in Text Settings. No emoji font ships in the build.
- Inline icons: sprite assets packed into one atlas (fewer draw calls).
- Repeated formatting: a Text Style Sheet entry used with `<style="name">` instead of the same rich text tags everywhere.
