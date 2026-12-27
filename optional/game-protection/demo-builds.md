# Demo builds that contain only the demo

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

A public demo gives everybody a build. In public cases it was the easiest source for a copy. The demo should therefore hold only what the demo shows. Hiding the rest behind a menu or a flag does not do that.

## Three ways to build it

| Way | Choose it when | Cost |
| :--- | :--- | :--- |
| **Own build profile**: own scene list, own define such as `DEMO`, own Addressables groups | The normal case. Demo and game share the code base | You must check what comes along (next section) |
| **Own content set**: assemblies and content folders per release, the demo refers only to its own | Unreleased content is worth a lot, or several demos are planned | Work on the structure early; it also helps for DLC |
| **Own project** with only the demo's files | A single demo of a confidential game, or an outside partner builds it | Two projects to maintain. Fixes must be carried over |

A cut-down copy of the full build made by deleting files afterwards is not on the list: references, texts and code stay behind.

## Take out

1. **Scenes**: only those of the demo in the profile's scene list.
2. **Code**: put unreleased systems in their own assemblies with a define constraint (`<symbol> || UNITY_EDITOR`), so the demo does not compile them. `if (isDemo)` leaves the code in; `#if` and define constraints remove it.
3. **Lists**: a "database" asset that lists all items, quests or characters pulls in everything. Give the demo its own list.
4. **Texts**: own localization tables for the demo.
5. **Progression data**: no later levels, prices, unlock tables, achievements to come.
6. **Tools**: cheats, debug menus, test scenes, level tools, analytics test keys.
7. **Addresses and keys**: a separate backend environment with its own keys and accounts. The demo must not be able to talk to the production backend with more rights than a demo needs.
8. **Shared depots**: on Steam a demo has its own app ID and can share depots with the game. A shared depot must contain nothing unreleased.

Then [compare the build with a list](build-contents.md). References come back with every merge, so do it for each demo build, not once.

## Limit what remains

- Choose a slice that shows the quality without explaining the whole system. The distinctive mechanic must be in the demo if it sells the game: accept that it can be imitated from there, and plan the time until release accordingly.
- Smaller textures and fewer variants help against reuse of art and against long downloads, but a demo that looks worse sells worse. Use it only for assets shown small anyway.
- A time limit or a limited festival demo shortens the period of easy access. Files already downloaded stay.
- An online requirement only for control annoys players and does not protect the files.

## Show without giving a build

- Trailer, screenshots and streams show look and rules, no files. Everything shown can be imitated, so plan the order: announce the distinctive mechanic when the remaining time to release is one you can live with.
- Clean the footage: no debug overlay, code names, internal version numbers, tools or partner names. Check the metadata of images.
- Store pages publish more than text: names of depots, branches, achievements and planned languages may become visible. Use neutral names from the start.
- Date and keep what you publish; it later shows who was first ([clones and law](clones-and-law.md)).

**Check:** the asset list contains only demo content; a search for five names of unreleased content finds nothing; the demo fails to sign in to the production backend; uninstalling and reinstalling works.
**Undo:** the demo is its own profile, so nothing in the game changes. Switch the demo app off in the store.

*Evidence: [findings](../../research/game-protection/findings/prerelease.md) P-F02 to P-F04, [code exposure](../../research/game-protection/findings/code-exposure.md) C-F14, [assets](../../research/game-protection/findings/assets.md) S-F01 to S-F07, [threat model](../../research/game-protection/findings/threat-model.md). What stores show publicly was not confirmed from their documentation. Marketing order and slice size are reasoning.*
