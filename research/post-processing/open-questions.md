# Open questions

Questions for Mark are asked with AskUserQuestion; answers move to PROGRESS.md Decisions.

- ARC: urp-tile-vrs-depth-fetch.md says MSAA forces a store in Tile-Only Mode, while the on-tile post pass can shader-resolve an MSAA source. Which holds in 17.7? (PR #103 edits that line: change it only after #103 merges.)
- ARC: Unity native back ends unchecked: Vulkan storage-image flag on render textures, Metal sRGB views, which WebGPU features URP requests (B10G11R11 render target fallback to RGBA16F).
