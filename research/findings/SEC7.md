# SEC7: Mods, user content, downloads

- URL: per finding
- Retrieved: 2026-12-25
- License: documentation, described in own words
- Status: done; archives and paths in SEC3-F06 to F08; mod.io only its overview page

## Findings

### SEC7-F01: AssetBundles hold no code, but changed data can hit weak spots of the engine; the CRC finds damage, not intent
- Claim: Unity asks for HTTPS and an integrity check on downloads; the CRC (32 bit, over the uncompressed content) finds damaged bundles; the `AssetFileHash` in the manifest is a version number, not a hash of the file. For own file lists: JSON and a .NET cryptographic hash.
- Source: https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/assets-managing-runtime/assetbundles-section/asset-bundles-integrity. Evidence: E1

### SEC7-F02: .NET gives no sandbox inside a process
- Claim: code access security has no effect in modern .NET; its attributes are ignored and restricting calls throw. `BinaryFormatter` cannot be made safe for foreign data according to Microsoft.
- Source: https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/5.0/code-access-security-apis-obsolete, https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide. Evidence: E1

### SEC7-F03: Images state their size in the header; `LoadImage` takes size and format from the file
- Claim: a PNG starts with an 8 byte signature and the IHDR chunk, whose data begins with width and height as four-byte integers in network order (bytes 16 and 20 of the file). `ImageConversion.LoadImage` can change size and format of the texture.
- Source: https://www.w3.org/TR/png-3/#11IHDR, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ImageConversion.LoadImage.html. Evidence: E1

### SEC7-F04: Steam Workshop: Steam delivers the files, the game has to read them safely; the legal agreement is reported per upload
- Claim: `m_bUserNeedsToAcceptWorkshopLegalAgreement` tells the game to send the player to the agreement. The implementation page describes no check of the content for the game.
- Source: https://partner.steamgames.com/doc/features/workshop/implementation. Evidence: E1; the second sentence is the absence of such a statement
