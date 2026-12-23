# Open questions

Questions for Mark are asked with AskUserQuestion; answers move to PROGRESS.md Decisions.

- Answered: MSAA in Tile-Only Mode. The 17.7 on-tile post pass resolves a 2x or 4x MSAA source on tile (source read); `urp-tile-vrs-depth-fetch.md` corrected.
- ARC: Unity native back ends unchecked: Vulkan storage-image flag on render textures, Metal sRGB views, which WebGPU features URP requests (B10G11R11 render target fallback to RGBA16F).

- Possible bugs (CPU): moved to `bug-reports.md` (C1, C2, C6).
- Research-level questions per domain: the Open questions section of each file in findings/.
