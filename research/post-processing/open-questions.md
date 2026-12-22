# Open questions

Questions for Mark are asked with AskUserQuestion; answers move to PROGRESS.md Decisions.

- ARC: urp-tile-vrs-depth-fetch.md says MSAA forces a store in Tile-Only Mode, while the on-tile post pass can shader-resolve an MSAA source. Which holds in 17.7? (PR #103 edits that line: change it only after #103 merges.)
- ARC: Unity native back ends unchecked: Vulkan storage-image flag on render textures, Metal sRGB views, which WebGPU features URP requests (B10G11R11 render target fallback to RGBA16F).

- Possible bugs (CPU): `VolumeManager.cs:375` lists the global default profile twice instead of the quality profile; the URP post template's `Dispose` has no null check (also UDC); the manual's with-volume snippet has its condition inverted and dereferences null. Verify (PP3 item 3, source read) before drafting reports.
- Research-level questions per domain: the Open questions section of each file in findings/.
