# SEC7: Mods, user content, downloads

- URL: per finding
- Retrieved: 2026-12-25
- License: documentation, described in own words
- Status: partial (archives, paths, images, Workshop limits, sandbox statements still to read)

## Findings

### SEC7-F01: AssetBundles hold no code, but changed data can hit weak spots of the engine; the CRC finds damage, not intent
- Claim: Unity asks for HTTPS and an integrity check on downloads; the CRC (32 bit, over the uncompressed content) finds damaged bundles; the `AssetFileHash` in the manifest is a version number, not a hash of the file. For own file lists: JSON and a .NET cryptographic hash.
- Source: https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/assets-managing-runtime/assetbundles-section/asset-bundles-integrity. Evidence: E1
