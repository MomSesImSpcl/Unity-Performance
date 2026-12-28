# Delivering content: access, integrity, encryption

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Seven things that are often confused:

| Property | Means | Does not mean |
| :--- | :--- | :--- |
| Access control | Only entitled accounts can download | Nobody passes the file on afterwards |
| Confidentiality | Unreadable without the key | Unreadable for a player whose game holds the key |
| Integrity | Changes by accident are noticed (CRC, hash) | Changes on purpose are noticed: an attacker computes a new hash |
| Authenticity | A signature shows that it came from you | Secret, or impossible to copy |
| Provenance | Signed statement about the origin | True, or impossible to remove |
| Compression | Smaller | Protected. Unity's own tools open built archives |
| Obfuscation | Harder to read | Secret |

## Hold content back until it is due

Remote delivery is worth it for protection when content must appear at a date or only for owners. Otherwise it only adds servers and an online requirement.

- **Put a file on the server when it may be seen.** Unity content catalogs list addresses, names and dependencies. A catalog with next month's boss gives it away, though the bundle itself is blocked. Keep one catalog per release and publish it with the content.
- **Hashed file names** hide the name in the address, not the content.
- **Let your backend decide.** It checks the player's ownership and returns a signed address with a short lifetime. CloudFront checks the expiry when the request starts; Cloudflare R2 allows one second to seven days. Whoever has such an address can use it until then.
- **Never ship the signing key or a bucket token.** Unity's Cloud Content Delivery has private buckets with tokens; a token inside the game belongs to everybody.
- In Addressables, `WebRequestOverride` adds your token to each request and `InternalIdTransformFunc` changes addresses. Set them before the first load.
- **Encrypted preload:** ship the content early in encrypted form and hand out the key at release. This is a sound use of encryption, because the key is really absent until that day. Use a new key for each release.

## Detect changed content

- The CRC that Unity stores per AssetBundle finds damaged downloads. It is no signature.
- For your own updates: sign a manifest with the hashes of all files, keep the private key off the build machines where you can, check the signature with a public key inside the game, then check each file against its hash. Include a version number and refuse one that is lower than the last accepted one, or someone replays an old manifest. For a self-made launcher use an implementation of The Update Framework instead of your own scheme.
- For the signature use RSA: `RSA.Create()`, `ImportParameters` with modulus and exponent, `VerifyData(…, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)`. `ECDsa.Create()` and `ImportRSAPublicKey` compile, but throw on Mono and IL2CPP ([tested in Players](../../research/game-protection/benchmarks/README.md), Windows).
- Check the hash on the file as you downloaded it, before Unity stores it. For LZMA bundles Unity may recompress the cached copy, so a file hash then fails on good content. For bundles that Unity downloads itself (`UnityWebRequestAssetBundle`, Addressables) only a CRC is possible. It finds damage; also in a signed manifest it does not stop a change on purpose, because a file can be padded until its 32-bit value fits.
- Stores already do this for what they deliver (Steam, App Store, Google Play). A second check pays only for content you deliver yourself.
- A check inside the game stops transport errors and simple exchange on the way. A person who changes the game can remove it.
- Do not check player files that mods may change ([modding](modding.md)).

## Encrypting files on the device

**What it does:** ready-made asset viewers no longer open the files. **What it does not do:** the game must decrypt them, so key and method are in the game. Somebody who searches the game for the key still gets the content, or takes it from the running game (memory, graphics capture). While a file is open, its key lies in memory as well. In an own test an AI agent decrypted the file within minutes in all twelve runs, however the key was hidden: [measured](obfuscation.md#what-it-costs-an-attacker-measured).

- Use it for content that is on disk before its release (key comes later), or against casual copying when a loading cost is acceptable.
- Leave it out for everything else: it costs loading time, makes patches larger and mod support harder.
- **It covers only the bundles you encrypt.** Scenes in the build, `Resources` and Unity's own data files stay open. Load what is worth protecting from an encrypted bundle, a whole scene too, and check that no scene of the build refers to it: then a plain copy is in the build too.
- **For bundles that load while the game runs:** [EncryptedBundleStream.cs](templates/EncryptedBundleStream.cs), next section.
- Never invent a cipher, and do not call XOR encryption. For a file that is decrypted once as a whole use AES-CBC with a new random IV per file, then HMAC-SHA256 over IV and ciphertext with a second key, and compare the HMAC with `CryptographicOperations.FixedTimeEquals` before you decrypt. Or use a maintained native library. `AesGcm` compiles too, but throws `PlatformNotSupportedException` on Mono and IL2CPP and works only on CoreCLR. Test in a Player of each backend and platform you ship.
- **Partial loading:** Unity reads parts of an LZ4 bundle from disk. A file that is encrypted as a whole must be decrypted completely first, in memory or into a cache file. Before the release date, or against casual copying, a cache file in plain form makes the encryption pointless. For an encrypted preload it is the right way: once the key is public, decrypt once, store the plain bundle and load it with `LoadFromFile`.
- **Patches:** encrypt with a new random value per build and every byte changes, so the store sends the whole file again. Encrypt only files that really changed.
- Order: compress, then encrypt. Encrypted data does not compress.
- Audio middleware can offer encrypted sound banks with a key in its settings. The key is in the game.
- Keys per player from a server: store them with Android Keystore, the Apple keychain or Windows DPAPI. These protect against other programs and users, not against the player.

### Encrypted AssetBundle that Unity reads through a stream

[EncryptedBundleStream.cs](templates/EncryptedBundleStream.cs) decrypts blocks of 64 KiB while Unity reads (ChaCha20-Poly1305, RFC 8439, compiled by Burst), so single assets load without the rest of the bundle. No plain copy is written. [Its tests](templates/EncryptedBundleStreamTests.cs) run in Edit Mode.

1. Build LZ4 bundles (`ChunkBasedCompression`), then call `EncryptedBundleStream.Encrypt` in the build. LZMA bundles would be unpacked into memory completely.
2. In the game: `AssetBundle.LoadFromStreamAsync(stream, 0, 32768)`, then `LoadAssetAsync`. Unity decrypts on a loading thread then, and no frame gets longer. With the synchronous calls the whole load, decryption included, falls into one frame. Keep the stream until after `Unload`, then dispose it. Each open bundle needs a stream of its own.
3. **Check `IsDamaged` after loading.** Unity only logs the exception of a stream and returns the damaged assets anyway. A file that is cut off throws in the constructor.
4. Burst must be on in the release build: without it the same code takes 5 to 8 times as long.
5. Garbage: Unity allocates a read buffer of the size you pass for each open bundle (64 KiB: 70 KB, 32 KiB: 37 KB, equally fast here). The stream adds 8 KB, because streams that are opened one after the other share their block of 64 KiB; streams open at the same time have one each.
6. **Tested on Windows x64 only.** The stream opens a real file with `FileStream`. On Android, `StreamingAssets` lies packed inside the app, so a bundle shipped there probably cannot be opened: copy it to `Application.persistentDataPath` first. Files that were downloaded or unpacked should work. None of this was tried on a device.

A different key for each file is not needed: every file has its own random value. An older version of the same file is accepted; the signed manifest above prevents that.

### Encrypted scenes and Addressables

- **A whole scene:** build it into an LZ4 bundle of its own, assets it shares with other scenes into a second one, encrypt both. Open both, then `SceneManager.LoadSceneAsync(bundle.GetAllScenePaths()[0])`. Unload the scene first, then the bundles, then dispose the streams. Mesh, textures, baked light, sound and script data arrived complete, and two asset viewers found none of them.
- With stripping, name the manifest of the bundles in `BuildPlayerOptions.assetBundleManifestPath`, so that engine classes that only a bundle uses stay in the build. Here a class that only the scene in the bundle used was there without it too: do not rely on that.
- **Addressables have no encryption of their own.** Local groups open in asset viewers like any bundle, with all values of `ScriptableObject`s. [EncryptedBundleProvider.cs](templates/EncryptedBundleProvider.cs) reads encrypted local bundles through the stream:
  1. Choose it in each group under *Asset Bundle Provider*, compression LZ4, and set `EncryptedBundleProvider.KeyFor` before the first load.
  2. Build the content, then encrypt each bundle file in place (write to a second file, then exchange them), then build the player with *Do not Build Addressables content on Player Build*. Otherwise the player build writes plain bundles again.
  3. Assets, prefabs, scenes and `WaitForCompletion` work as before. A wrong key or a cut file shows as a failed load. A damaged block inside a bundle is only logged.
  4. Local groups only: it neither downloads nor caches. For remote content download the file yourself.
  5. Tested on Windows x64 only. On Android local groups lie in `StreamingAssets` inside the app, where the stream probably cannot open them (untested).

### Balance numbers

Level curves, drop chances, damage tables or prices in a `ScriptableObject` stand in the build as plain numbers. If they are worth hiding, keep the `ScriptableObject` for the Editor only (an Editor assembly, or no reference from the build), let a build step write its values without field names into one small encrypted file, and read that file once at the start in the assembly with the [valuable logic](obfuscation.md#structure-the-code-one-core-assembly-with-what-a-clone-needs). For a file that small any authenticated cipher that works on your backend is fast enough. In the test a search for the numbers found them in the plain build and not in the other one. The field names stay in the code unless that assembly is obfuscated. The key is in the game here too.

### What checking and decrypting cost

**Measured** in Unity 6000.7 on one desktop PC, one LZ4 bundle of 43 MiB with 8 textures, file cache warm ([conditions](../../research/game-protection/benchmarks/README.md#2-cost-of-checking-and-decrypting-a-bundle)):

| Way | IL2CPP | CoreCLR | Additional peak memory | Garbage per load |
| :--- | ---: | ---: | ---: | ---: |
| `LoadFromFile` | 30 ms | 34 ms | 34 to 42 MiB | 0.02 to 0.04 MiB |
| with CRC check | 156 ms | 166 ms | 43 to 47 MiB | – |
| SHA-256 of the file first | 596 ms | 333 ms | 34 to 46 MiB | – |
| **`EncryptedBundleStream`** | **122 ms** | **124 ms** | 30 to 31 MiB | 0.2 to 0.3 MiB |
| the same, one of the 8 textures (plain file: 6 and 14 ms) | 17 ms | 28 ms | 18 to 19 MiB | 0.2 to 0.3 MiB |
| AES and HMAC of .NET in the same kind of stream | 1521 ms | 340 ms | 31 to 32 MiB | 0.4 to 0.8 MiB |
| AES of the whole file, then `LoadFromMemory` | 1084 ms | 180 ms | 246 to 351 MiB | 128 to 213 MiB |

So check a downloaded bundle **once after the download**, not at each load, and keep the cryptography of .NET under IL2CPP away from everything a player waits for. Most of the stream's extra time is the decryption: about 100 ms for this bundle, against 14 ms for the same reads from a plain `FileStream`.

**While the game runs** ([measured](../../research/game-protection/benchmarks/README.md#2-cost-of-checking-and-decrypting-a-bundle), same bundle): loaded asynchronously, the longest frame was 0.8 ms with the encrypted and with the plain file under IL2CPP, 2.1 and 1.4 ms under CoreCLR, with single frames up to 15 ms in both. Loaded synchronously, it was 122 and 127 ms instead of 35 ms. A small scene of 1.8 MB took no longer from an encrypted bundle, and its longest frame (12 to 14 ms, the activation) was the same. Phones and slow disks were not measured: measure on the weakest target device.

## Before you choose

1. Must the game start offline? Then content and keys must be there before; plan a grace period.
2. What happens when the service is down on release day, or closed in some years? Prepare a last version that needs no key.
3. How do you take back a broken release? Keep the last catalog and bundles, and allow the rollback in the signature's version rule on purpose.
4. Who pays for the traffic of your own delivery network, also when a file is shared or fetched again and again?

**Check:** without entitlement, a request for an unreleased file fails; an expired address fails; a changed manifest is refused; the game starts offline as planned.
**Undo:** build the content into the Player again, or publish the previous catalog.

*Evidence: [findings](../../research/game-protection/findings/assets.md) S-F03, S-F06, S-F08 to S-F26, [integrity](../../research/game-protection/findings/integrity.md) I-F17, [watermarking](../../research/game-protection/findings/watermarking.md) W-F01 to W-F03. Patch size, traffic and encrypted preload are reasoning.*
