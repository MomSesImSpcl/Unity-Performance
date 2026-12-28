# Assets and content delivery
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### S-F01: Everything in Resources folders ships
- Claim: Assets in Resources folders are always included in the Player build, even when nothing references them.
- Conditions: 6000.7.
- Source: S51 (Resources system)
- Evidence: E1
- Use: Keep unreleased or internal assets out of Resources.

### S-F02: StreamingAssets files are copied unchanged
- Claim: Files under Assets/StreamingAssets are copied into the Player output without modification.
- Conditions: On Android and Web they are reached by URL.
- Source: S52 (StreamingAssets)
- Evidence: E1
- Use: Anything placed there is readable as the original file. Never put internal data there.

### S-F03: Unity's own tools open built archives
- Claim: Every Editor installation includes WebExtract, which extracts files from a Unity archive such as an AssetBundle, and binary2text, which shows serialized object data.
- Conditions: binary2text is mainly useful when type information is included.
- Source: S53 (analyze built assets)
- Evidence: E1
- Use: Bundles are a container, not protection.

### S-F04: The BuildReport API lists what a build contains
- Claim: BuildReport gives packed assets per object, every file written, and for content directory builds the root asset paths.
- Conditions: packedAssets covers Player and AssetBundle builds; GetRootAssetPaths covers ContentDirectory builds.
- Source: S54, S55, S56 (BuildReport members)
- Evidence: E1
- Use: Check the report in CI and fail the build on forbidden paths or names.

### S-F05: Unity keeps a build history for Player and content directory builds
- Claim: Every Player or content directory build adds files that describe how it ran and what it produced.
- Conditions: 6000.7.
- Source: S57 (analyze builds)
- Evidence: E1
- Use: Use it to audit releases; treat the history itself as internal.

### S-F06: Content directory builds produce a readable manifest
- Claim: A content directory build writes content files named by hash and a JSON build manifest with the content files, dependencies and loadable objects and scenes.
- Conditions: Hashed names hide file names, not contents.
- Source: S58 (create content directories)
- Evidence: E1
- Use: Do not rely on hashed names to hide content.

### S-F07: Preloaded assets and always-included shaders ship by setting
- Claim: Player Settings preloaded assets are loaded at start and kept alive; Graphics settings has an Always Included Shaders list.
- Conditions: Both pull content into the build without a scene reference.
- Source: S59 (PlayerSettings.GetPreloadedAssets), S60 (GraphicsSettings)
- Evidence: E1
- Use: Include both lists in the release content audit.

### S-F08: AssetBundle CRC detects corruption; it is not a signature
- Claim: Unity generates a 32-bit CRC per bundle, which load APIs can check; AssetFileHash is a true content hash; IncrementalBuildHash is not.
- Conditions: The page read describes corruption checks. It names no built-in signing or encryption.
- Source: S61 (AssetBundle integrity)
- Evidence: E1
- Use: For tamper resistance, verify a signed manifest yourself or control delivery over HTTPS with expected hashes from your server.

### S-F09: A remote catalog is downloaded and replaces the local one
- Claim: Addressables uses one catalog; if the remote hash differs from the local one, the remote catalog is downloaded and cached.
- Conditions: Addressables 2.7.
- Source: S38 (content catalogs)
- Evidence: E1
- Use: The catalog describes your content to anyone who has it. Do not add unreleased content to a public remote catalog before release.

### S-F10: Addressables lets code rewrite requests and URLs
- Claim: Addressables.WebRequestOverride edits each download request; InternalIdTransformFunc changes load URLs. Both must be set before the operation starts.
- Conditions: Addressables 2.7.
- Source: S04 (transform internal IDs)
- Evidence: E1
- Use: Use them to attach short-lived tokens issued by your server.

### S-F11: Cloud Content Delivery supports private buckets with access tokens
- Claim: A bucket can be private; its access tokens are managed in the dashboard, at most 20 per bucket.
- Conditions: A token shipped inside the client is readable by anyone with the build.
- Source: S32 (dashboard)
- Evidence: E1
- Use: Keep bucket tokens out of the client, or treat that content as public.

### S-F12: Presigned R2 URLs work for anyone who holds them
- Claim: A presigned URL authorises whoever has it until expiry; expiry is 1 second to 7 days.
- Conditions: Cloudflare R2 S3 API.
- Source: S09 (presigned URLs)
- Evidence: E1
- Use: Issue short expiry, per user, from your server.

### S-F13: CloudFront signed URLs carry an expiry checked at request time
- Claim: Signed URLs include an expiry date and time, which CloudFront checks when the request is made.
- Conditions: AWS; price not read.
- Source: S05 (signed URLs)
- Evidence: E1
- Use: Gate unreleased downloads behind a server that signs after checking entitlement.

### S-F14: Cloudflare WAF can validate HMAC tokens with a lifetime
- Claim: A rule can require a timed HMAC token in the URL.
- Conditions: Plan requirement not read.
- Source: S08 (token authentication)
- Evidence: E1
- Use: An option for your own origin; keep the secret off the client.

### S-F15: Audio middleware can load encrypted banks with a key held by the game
- Claim: The advanced settings of one audio middleware take a key for loading encrypted banks.
- Conditions: The key is in the game. The Unity settings page could not be read.
- Source: S37 (Unreal integration settings; paid product, name and link left out)
- Evidence: E1
- Use: Delays casual copying of audio only.

### S-F16: Android Keystore protects device keys from extraction
- Claim: Key material of Android Keystore keys is protected from extraction and can be bound to secure hardware.
- Conditions: Protects keys generated or stored on the device, not a secret you ship in the APK.
- Source: S20 (security features)
- Evidence: E1
- Use: Use it for per-user tokens, not for a key that decrypts your shipped assets.

### S-F17: Apple keychain and Windows DPAPI protect per-user data
- Claim: The keychain is an encrypted database for small secrets; DPAPI with CurrentUser scope can be decrypted only by the same user.
- Conditions: The user who owns the device can use what your game stores for them.
- Source: S21, S39
- Evidence: E1
- Use: Same rule: session secrets, not shipped master keys.

### S-F18: Hard-coded keys are advised against
- Claim: OWASP says not to hard-code keys into application source code, and to store keys apart from encrypted data.
- Conditions: Server-oriented guidance.
- Source: S19 (cryptographic storage)
- Evidence: E1
- Use: A bundle key inside the build is only delay. Fetch per-content keys from a server after an entitlement check if the content must stay closed.

## Open
- Built-in encryption or signing for AssetBundles, Archive files or content directories in 6000.7: the integrity page names none; a full search of the manual was not done.
- Addressables duplicates, bundle dependencies, Build Layout report details, Localization, sprite atlases: not extracted.
- Import settings (max size, compression, Read/Write, mesh optimisation, stripping of unused data) as delivery factors: the settings exist (model importer page), effects not extracted.
- Addressables AssetBundle encryption page: 404.
- Azure Front Door and Azure CDN token auth: pages not extracted.
- Bank or file package encryption of a second audio middleware: no official page found; a forum answer in search results says it is not built in.
- YooAsset encryption hooks: README and repository page showed no statement.
