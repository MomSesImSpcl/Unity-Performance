# What each kind of asset gives away, and what can stay with you

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

**Rule for all rows:** whatever is drawn or played on a player's device can be recorded from there, however it is stored. Encryption changes how soon someone gets the file, not whether. So decide per row what need not be delivered.

| Asset | Must be on the device | Can stay with you | After it is shown |
| :--- | :--- | :--- | :--- |
| Textures, sprites, atlases, UI art | Compressed image at display size | Layers, large sources, unused variants, channel sources | Copyable at the delivered quality |
| Fonts | Font file or atlas with the characters used | Full font file, if you ship an atlas. Check the license: many forbid shipping the file | Glyphs readable |
| Meshes, skeletons, blend shapes | Optimized geometry, weights, used shapes | Sculpt, subdivision source, control rig, unused levels of detail | Geometry can be captured from the graphics card |
| Animations | Baked clips | Rig controls, motion capture source, layers | Movement visible |
| Materials | Property values | Material authoring files | Look can be imitated |
| Shaders, compute shaders | Compiled variants, with names of properties and keywords | HLSL source, Shader Graph, comments | Compiled code can be read, with effort |
| VFX Graph, particles | Compiled graph or particle settings | Graph source, source simulations | Look visible |
| Audio, music, voice | Encoded files or banks | Project, stems, takes, unused takes | Recordable at full quality |
| Video | Encoded file or stream | Project, raw footage | Recordable |
| Dialogue, localization | The texts for this release and language | Unreleased texts, notes for translators, choices not yet live | Readable as text |
| Levels, world maps | Geometry and placement near the player | Tools, rules that built them, regions not yet open | Can be rebuilt from footage |
| `ScriptableObject` data, AI definitions, quests | Values the client simulates | Editor-only fields, comments, future entries; on a server: conditions and rewards | Behavior can be observed |
| Procedural generation | The result, if a server or the build step generates it; else rules and seeds | Rules, weights, seeds of what is not yet revealed | Results allow guesses about rules |
| Economy, balancing | Values that are displayed | Formulas and tables, if a server decides | Can be estimated from many observations |
| Coming DLC, seasons | Nothing until release | Everything | – |
| Licensed third-party assets | What the license allows, in the form it demands | The original package. Never in public repositories or mod kits | See the license |

## Choose by value

- **Unreleased content** first: keep it out of the build, the catalog, the texts and the store depots ([build contents](build-contents.md)). A leak here costs a surprise that cannot be repaired.
- **Data with rules inside** (economy, generation, quest conditions) second: a server can return results only, if the game is online anyway ([server](server-side.md)).
- **Art and audio that already shipped** last: there is no technical measure that keeps them on the device and uncopyable. What works are dated source files, registration, store reports ([clones and law](clones-and-law.md)).
- **Procedural generation at build time** keeps the generator private and gives up endless variety. Good for a fixed world, useless for a game that sells new runs.

**Check:** for the most valuable asset of each row, look at the built data and confirm that nothing from the column "Can stay with you" is there.

*Evidence: [findings](../../research/game-protection/findings/assets.md) S-F01, S-F02, S-F03, S-F18. The table is reasoning from how a Player works, not a measurement of recovery quality. Licenses differ; read them.*
