# CT1: creator repository triage (annulusgames, hadashiA, mackysoft, Dreaming381, mob-sakai, bartofzo, nuskey8)

Triage file, done the way J01 triaged Cysharp (J15.md, Z483.md). Rows: Z841 to Z922 (stage 1) and Z923 to Z954 (stage 2) in research/sources.md; stage 2 also changed Z496 and Z571 to `todo`.

- URL: https://github.com/orgs/annulusgames/repositories ; https://github.com/hadashiA ; https://github.com/mackysoft ; https://github.com/Dreaming381 ; https://github.com/mob-sakai ; https://github.com/bartofzo ; https://github.com/nuskey8
- Retrieved: 2026-12-22; GitHub REST API repository listings (public metadata: fork, archived, language, licence, last push, stars), then READMEs and package manifests (`package.json` `unity` field, `.csproj` `TargetFramework(s)`) at each default-branch head. No clone, no download, no source read in depth, no probe.
- License: per repository (GitHub licence API), in the tables below. `-` means GitHub found no licence file.
- Status: done (triage only; stage 2 re-triage 2026-12-22 after Mark's CT1 answers)

Task: Mark, 2026-12-22 (HANDOFF.md Decisions, "creator repos"). Skip rule: Mark, 2026-12-22, later the same day: "If those repos can be usefull while coding in unity, we should not skip them. Unity can aslo be build into a headless server." So a repository is kept when it can be useful while coding in Unity: runtime libraries, libraries usable in a Unity headless or dedicated server build, shared client/server code, and Editor or build tooling that helps Unity work (code generators, analyzers, profiling or test tools). A repository is skipped only when it has no use in Unity (non-Unity platform, another language with no Unity use, personal site, empty, or a repository that shows no technique useful in Unity).

Stage 2 (Mark, 2026-12-22, HANDOFF.md Decisions "CT1 questions"; stage 1 had skipped demos and repositories without a licence file, which was not Mark's wording): demos, examples and samples that show a technique useful in Unity are kept; a missing licence file is a note, never a skip reason (we read, we do not copy code); .NET 8+-only libraries are kept when useful on the CoreCLR player (.NET 10) and marked "CoreCLR player only".

Classes used below:

- **(a) perf**: kept; a runtime library or technique with a performance angle (allocation, CPU, GPU, memory, load time, build size). Row status `todo`; probe item proposed where it overlaps a job the knowledge covers.
- **(a) use**: kept; useful while coding in Unity, but no performance job (workflow, Editor, build, test tooling or a feature component). Row status `todo`: README and source read for performance-relevant behaviour only (allocations, Editor or build cost); no probe proposed.
- **CoreCLR player only**: kept library with no netstandard target; it cannot load on Mono or IL2CPP players, only on the CoreCLR player.
- **covered**: already measured or queued in probe batches V43 to V49 (brief `v46-v47-brief.md`, overlap-audit.md).
- **skipped**: no use in Unity, with the reason. As in J01 (J15.md "Cysharp triage, not listed"), the skips of one account share one grouped `skipped` row.

"Unity" in the tables is the minimum the repository claims (`package.json` `unity` field, README requirement or badge). None of the kept repositories claims Unity 6.7 (6000.7) support or testing; 6.7 behaviour is unknown for all of them until probed. "Pushed" is the last push to any branch (GitHub `pushed_at`).

Search for earlier coverage: `research/sources.md`, `research/findings/` and `knowledge/` on `origin/main` were searched for every kept name. Only TweenPerformance (S01-F01, README read), LitMotion and VContainer (S01 row) were found. Other hits were unrelated: NRandom only as part of `NonRandomized`, YamlDotNet only in a post title listed by M03.

## annulusgames (organization)

29 repositories. Excluded (7 archived, 0 forks): LucidInput, LucidRandom, LucidEditor, UnityCodeGen, SceneSystem, MagicTween (Entities tween library, archived 2025-02), NavStack.

Covered: LitMotion (S01 row; V43 T1 measured), ZeroMessenger (V46 E2, row Z843), Alchemy (V49 S2, row Z844).

| Row | Repo | Class | Job | Knowledge topic or overlap group | Unity | Licence | Pushed | Proposed probe item |
|---|---|---|---|---|---|---|---|---|
| Z841 | uPools | (a) perf | GameObject and generic object pools; async pools (UniTask), Addressables pool | Pools: overlap-audit group 12, `zero-gc/pool-family.md`; V46 P1 | 2019.4 | MIT | 2024-07-06 | Add to V46 P1 (XPool, `UnityEngine.Pool`, hand pool): rent/return ns and B, warm and growing |
| Z842 | BurstLinq | (a) perf | Burst-compiled LINQ aggregates (`Sum`, `Average`, `Min`, `Max`, ...) over arrays, `List<T>`, `NativeArray<T>`, `Span<T>`; Unity version of SimdLinq | Struct LINQ: overlap-audit group 5 (L1); J02 (SimdLinq .NET 7 only) | 2020.1 | MIT | 2024-03-21 | Add to L1: BurstLinq against ZLinq, System.Linq, hand loop and a Burst job, 1k to 1M elements, Mono and IL2CPP; first-call cost |
| Z843 | ZeroMessenger | covered | Zero-allocation in-memory pub/sub | Events: group 6 (E1) | see V46 | MIT | 2025-02-17 | Queued: V46 E2 |
| Z844 | Alchemy | covered | Editor attributes plus serialization extensions (Dictionary, HashSet) | V49 S2 (serialization part only) | see V49 | MIT | 2026-11-20 | Queued: V49 S2 |
| Z845 | EntitiesEvents | (a) perf | Inter-system events for Unity ECS, Burst-compatible | `jobs-burst-dots/ecs-systems.md` (DynamicBuffer, singletons); no events-in-ECS group | 2022.3 | MIT | 2023-11-27 | New: EntitiesEvents against a singleton `DynamicBuffer` event queue and event entities via ECB, 1k and 100k events per frame; first check that it compiles on Entities 6.7 |
| Z846 | ComponentCacheGenerator | (a) perf | Source generator that writes `GetComponent` caches for `[RequireComponent]` types | csharp-rules (GetComponent caching) | 2022.2 | MIT | 2024-02-23 | None (generated code replaces the hand-written Awake cache); read the generated code |
| Z847 | Arch.Unity | (a) perf | Arch ECS integration for Unity, incl. Arch queries in the C# Job System | V47 A2 (Arch against Entities) | 2022.2, Burst 1.6 | MIT | 2025-09-10 | Add to V47 A2 as the Unity integration route (Arch.Unity.Jobs) |
| Z848 | LucidAudio | (a) perf | Simple audio player for Unity (repo description; API not read) | `audio/audio-runtime-costs.md` | 2019.4 | MIT | 2024-02-08 | New, small: LucidAudio play against `PlayOneShot` and a hand AudioSource pool: ns and B per play |
| Z849 | UnityPhysics2DPlugin | (a) perf | Pseudo-2D constraints for Unity Physics (DOTS) | Physics: group 11 (Ph1 2D, Ph2 DOTS) | 2022.3 | MIT | 2023-10-22 | Question for Mark (version 0.1.0) |
| Z850 | TweenPlayables | (a) use | Tween tracks and clips for Timeline | Tweening group 1 is runtime code, not Timeline | 2020.1 | MIT | 2024-03-28 | None |
| Z851 | DebugUI | (a) use | Framework for building debugging tools on UI Toolkit | Tooling | 2022.1 | MIT | 2024-08-17 | None |
| Z852 | EnhancedOnScreenStick | (a) use | Virtual joystick for Input System and uGUI | Input | 2020.1 | MIT | 2024-03-31 | None |
| Z853 | UnityProgressBar | (a) use | uGUI progress-bar components | UI | 2019.1 | MIT | 2024-04-06 | None |
| Z854 | UnityEditorIcons | (a) use | Editor: built-in icons as properties | Editor tooling | 2019.4 | MIT | 2023-01-08 | None |
| Z855 | CsprojLangVersionProcessor | (a) use | Editor: sets `LangVersion` in generated `.csproj` (C# 10/11 features in the IDE) | Same job as Cysharp CsprojModifier (Z496); J06-F28 | 2022.2 | MIT | 2024-03-26 | None |
| Z856 | ChainingAssertion-Unity | (a) use | Assertion library for the Unity Test Framework (README: `AsDynamic()` fails on IL2CPP) | Test tooling | 2019.2 | MIT | 2024-01-08 | None |
| Z857 | TypeScriptImporter | (a) use | Editor importer: `.ts` to JavaScript, or to Lua with TypeScriptImporter.Lua (needs TypeScript, TypeScriptToLua installed) | Scripting tooling, near V47 L2 | 2021.3 | MIT | 2025-01-11 | None |
| Z858 | unity-script-templates | (a) use | Script templates | Editor tooling | - | MIT | 2023-11-17 | None |
| Z923 | ECS-Breakout-Sample | (a) use | Breakout sample game in Unity ECS (stage 2) | Entities usage | not stated | MIT | 2023-10-14 | None (reading) |
| Z924 | UGUIAnimationSamples | (a) use | uGUI animation examples with LitMotion and UniTask (stage 2) | Tweening (T1) usage | not stated | Unlicense | 2024-02-09 | None (reading) |

Skipped (grouped row Z859): TweenPerformance (covered: S01-F01 read its README and treats its 17-library IL2CPP figures as vendor claims; V43 T1 measured tweens with own harness).

Counts: 7 excluded, 21 kept (3 covered, 7 (a) perf, 11 (a) use), 1 skipped (covered).

## bartofzo

2 repositories. Excluded: none.

| Row | Repo | Class | Job | Knowledge topic or overlap group | Unity | Licence | Pushed | Proposed probe item |
|---|---|---|---|---|---|---|---|---|
| Z860 | NativeTrees | covered | Burst octree and quadtree | V46 N2 | 2021.3 | MIT | 2024-04-02 | Queued: V46 N2 |
| Z861 | BlobHashMaps | (a) perf | Read-only hash map and multi-hash map inside BlobAssets (one map per entity); README claims 20-30% faster than `NativeHashMap`/`NativeMultiHashMap` | `jobs-burst-dots/ecs-systems.md` (BlobAsset) | not stated | MIT | 2023-01-09 | New: BlobHashMap against `NativeHashMap` and `NativeParallelMultiHashMap` lookups in a Burst job, 1k to 1M keys, plus build cost; first check it compiles on Entities 6.7 |

Counts: 0 excluded, 2 kept (1 covered, 1 (a) perf), 0 skipped.

## Dreaming381

24 repositories. Excluded (4 forks, 2 archived): forks acl, codemaid, dmotion-runtime, TextMeshDOTS; archived Kinemation-Graph, Psyshock-Community.

| Row | Repo | Class | Job | Knowledge topic or overlap group | Unity | Licence | Pushed | Proposed probe item |
|---|---|---|---|---|---|---|---|---|
| Z862 | Latios-Framework | covered (part) | DOTS framework 0.16.8: Core, Aux ECS, QVVS Transforms, Calci, Psyshock, Myri, Kinemation, Calligraphics, LifeFX, Unika. Same row: Latios-Framework-Source-Generators (its netstandard2.0 generators and analyzers) and HarfbuzzUnity (native text-shaping plugin for Calligraphics) | V49 L3 (Psyshock, Kinemation only) | 6000.3, Entities 1.4.8 | Unity Companion License for Unity-dependent projects (LICENSE.md; GitHub: NOASSERTION) | 2026-12-13 | Queued: V49 L3. Other modules: question for Mark |
| Z863 | Latios-Framework-Documentation | (a) perf | Docs with optimization case studies: Optimization Adventures parts 1-19 (find pairs, collision layer build, command buffers, frustum culling, transform hierarchy, LODs, operation reduction), Tech Adventures 1-12 (source generators, physics, networking), Performance Tips: Vectorization | Burst, DOD, algorithms (TASK.md J: optimization discussions) | - | - | 2026-12-21 | None (reading source) |
| Z864 | LatiosFrameworkMiniDemos | (a) perf | Demos incl. a vanilla Unity against Latios comparison pair for transforms and rendering (README) | Harness for V49 L3 | 6000.0.23f1 and 6000.3.3f1 projects | MIT | 2026-01-12 | Reuse the comparison pair for V49 L3 |
| Z865 | AclUnity | (a) perf | Native plugin for the Animation Compression Library, callable from Burst; README: written for the Latios Framework | V49 L3 (Kinemation) | not stated | MIT | 2026-11-11 | Part of V49 L3: clip memory and sampling cost against Unity's animation compression |
| Z866 | Latios-Framework-Add-Ons | (a) use | Extra modules: Anna, Cyline, FlowFieldNavigation, KAG50, LatiosNavigator, Mash, MecanimV1, MecanimV2, Peekaboo, Ribbons, Shuriken, Smoothie, Terrainy, Waitress (net10.0 projects); README: some need prerelease framework versions | Latios | Latios versions | NOASSERTION | 2026-11-22 | None |
| Z925 | ATAR | (a) use | Latios open project #2, a game (stage 2) | Latios usage, outdated APIs | 2020.3.30f1, Latios 0.6 | MIT | 2022-09-27 | None (reading) |
| Z926 | Free-Parking | (a) use | Latios open project #3, framework exploration (stage 2) | Latios usage | 6000.0.23f1, Latios 0.12 preview | - | 2025-02-26 | None (reading) |
| Z927 | LFC | (a) perf | Latios community project with Psyshock CollisionWorld and unique-mesh test scenes (stage 2) | V49 L3 | Latios project | NOASSERTION | 2025-09-28 | Reuse its CollisionWorld scenes in V49 L3 |
| Z928 | lsss-wip | (a) use | Latios Space Shooter Sample, open DOTS game (stage 2) | Latios usage; candidate scene for V49 L3 | 6000.3.18f1, Latios 0.16 preview | MIT | 2026-12-07 | Candidate scene for V49 L3 |
| Z929 | HeartPromoDOTS | (a) perf | Teaching repo: jobs and Burst in GameObject projects (stage 2) | `jobs-burst-dots` | not stated | MIT | 2021-05-07 | None (reading) |
| Z930 | BurstGenericsTest | (a) perf | Generic jobs with Burst behind a fluent API (2020, Burst 1.x era; stage 2) | `jobs-burst-dots` (Burst generics) | not stated | MIT | 2020-10-08 | None (reading) |
| Z931 | Kinemation-Skinning-Prototype | (a) perf | Custom skinned-mesh rendering prototype; README lists CPU against GPU trade-offs (stage 2) | Context for V49 L3 Kinemation | 2020.3.30f1, DOTS 0.50 | - | 2022-07-03 | None (reading) |

Skipped (grouped row Z867): .github (contribution guidelines), Dreaming381.github.io (personal site), Hack-Labs (development repository for contributors only) and Construction-Site (in-progress breaking refactors): development copies of Latios-Framework (Z862), no Unity use beyond the main repository.

Counts: 6 excluded, 14 kept (Latios-Framework covered in part with 2 repos in its row, 7 (a) perf, 4 (a) use), 4 skipped.

## mackysoft

36 repositories. Excluded (6 forks, 4 archived): forks FaceMeshBarracuda, openupm, UnityCapture-URP, UnityNaturalMCP, UniVRM, VContainer; archived Choice (archived 2026-10, still queued in V46 W1), PoolManager, UniData, Unity-ManualActivation.

| Row | Repo | Class | Job | Knowledge topic or overlap group | Unity | Licence | Pushed | Proposed probe item |
|---|---|---|---|---|---|---|---|---|
| Z868 | Moira | covered | Weighted selection for .NET | V46 W1 | see V46 | MIT | 2026-09-08 | Queued: V46 W1 |
| Z869 | XPool | covered | Object pools | V46 P1 | see V46 | MIT | 2023-08-20 | Queued: V46 P1 |
| Z870 | Vision | (a) perf | `CullingGroup` API wrapper (README: "High performance") | `unity-api/update-architecture.md` (CullingGroup) | 2019.4 | MIT | 2022-05-04 | New: Vision against raw `CullingGroup`, `Renderer.isVisible` polling and `OnBecameVisible`, 1k and 10k targets: ns per frame, B |
| Z871 | Yggdrasil | (a) perf | Behavior trees, netstandard2.1: shared tree definitions, per-agent runners; MessagePack 4 persistence | No knowledge topic (new job) | netstandard2.1 | MIT | 2026-12-22 | Question for Mark (created 2026-09-25, 0 stars) |
| Z872 | Modiferty | (a) use | Property modification (repo description) | Gameplay | 2019.4 | MIT | 2024-09-03 | None |
| Z873 | Navigathena | (a) use | Screen navigation (uGUI, UI Toolkit, Addressables, VContainer adapters) | UI flow | 2021.3 | MIT | 2026-10-23 | None |
| Z874 | MasterTools | (a) use | Import tool: Excel or spreadsheet tables into a generated MasterMemory database | Master data (group 12) tooling | 2021.3 | MIT | 2024-08-16 | None |
| Z875 | MessagePack-AsyncReactivePropertyExtensions | (a) use | MessagePack-CSharp formatters for UniTask `AsyncReactiveProperty` | Serialization add-on | 2018.4 (MessagePack) | Apache-2.0 | 2023-09-16 | None |
| Z876 | ucli | (a) use | CLI for Unity automation: Unity-backed checks, tests and builds for CI (preview) | Build and test tooling | not stated | MIT | 2026-08-14 | None |
| Z877 | Unity-SerializeReferenceExtensions | (a) use | Editor: type popup for `[SerializeReference]` fields | Editor tooling | 2021.3 | MIT | 2026-10-21 | None |
| Z932 | Unity-DOTS-Examples | (a) perf | ECS, Job and Burst example project (2021, pre-1.0 Entities era; stage 2) | `jobs-burst-dots` | not stated | - | 2021-08-04 | None (reading) |
| Z933 | Unity-GitHubActions-Tutorials | (a) use | CI tutorials for Unity with GitHub Actions; same row: Unity-GitHubActions-AutomaticTest-Example, -Build-Example, -ExportPackage-Example (stage 2) | CI tooling | not stated | MIT | 2021-04-19 | None |
| Z934 | Unity-InputSystem-Examples | (a) use | Input System usage examples (stage 2) | Input | not stated | MIT | 2021-11-07 | None |
| Z935 | VContainer-Examples | (a) use | VContainer integration examples (UniRx, MessagePipe) (stage 2) | DI (D1) usage | not stated | MIT | 2021-11-05 | None |
| Z936 | UniVRM-UTS2Extensions | (a) use | UniVRM export and import of the UTS2 shader (stage 2) | Avatars, shaders | 2019.4 (UniVRM 0.95.1) | - | 2022-02-21 | None |

Skipped (grouped row Z878): .github, mackysoft (profile), mackysoft-zenn-contents (articles repo), actions (reusable GitHub Actions, shell), agent-bundle and agent-distribution (AI-agent skill tooling, net8.0), dotnet-foundations (general .NET infrastructure: file-system path snapshots, JSON canonicalization, JSON Schema generation; netstandard2.1 builds exist but no Unity use stated), GUID-Generator (WPF app).

Counts: 10 excluded, 18 kept (2 covered, 3 (a) perf, 13 (a) use), 8 skipped.

## hadashiA

136 repositories. Excluded (85 forks, 1 archived): forks include MemoryPack, MessagePack-CSharp, MessagePipe, UniTask, ILSpy, coreclr and 79 others (listing: `gh api users/hadashiA/repos`); archived UniTaskPubSub.

Covered: VContainer (S01 row; V43 D1), VitalRouter (V46 E2, row Z879), VYaml (V47 Y1, row Z880).

| Row | Repo | Class | Job | Knowledge topic or overlap group | Unity | Licence | Pushed | Proposed probe item |
|---|---|---|---|---|---|---|---|---|
| Z879 | VitalRouter | covered | Source-generated messaging with async pipeline | V46 E2 | see V46 | MIT | 2026-12-15 | Queued: V46 E2 |
| Z880 | VYaml | covered | YAML | V47 Y1 | see V47 | MIT | 2026-12-16 | Queued: V47 Y1 |
| Z881 | ChibiRuby | (a) perf | mruby VM in pure C# (Unity package 1.7.0), debugger (DAP); VitalRouter.MRuby integration | Embedded scripting: V47 L2; `other-languages/lua.md` | 2021.3 | MIT | 2026-12-14 | Question for Mark: add to V47 L2 although the script language differs |
| Z882 | DryDB | (a) perf | Read-only embedded B+Tree key/value database, pure C#, Unity package 1.2.1 (IL2CPP stated); README: 17 ns point lookup against SQLite 552 ns (.NET 10, Apple M) | Master data: group 12, `zero-gc/library-selection-more.md:10` (MasterMemory against SQLite) | 2022.2 | MIT | 2026-12-10 | New, master-data group: DryDB against MasterMemory 4.0.0, `Dictionary` and CsSqlite (Z904): point-lookup ns and B, open or load time, memory, Mono and IL2CPP |
| Z883 | NoJsonSchema | (a) perf | Generates C# types plus a zero-dependency UTF-8 JSON parser and emitter from JSON Schema (netstandard2.0/2.1; Unity and IL2CPP named) | JSON: group 8 (J1) | netstandard2.0 | MIT | 2026-06-09 | Add to J1 (`JsonUtility`, STJ generated contexts): ns and B per call |
| Z884 | Unio | (a) perf | I/O utilities on native memory areas; README: keeps buffers off the managed GC heap (version 0.0.1) | Load time; `AsyncReadManager` mentions in `rendering-engine/mesh-compression-async-upload.md` | 2021.3 | MIT | 2026-12-05 | New: Unio against `File.ReadAllBytes` and `AsyncReadManager.Read`, 1 MB and 64 MB: ms and managed B |
| Z937 | LiquidUI | (a) use | Soft shapes on Unity UI with Catmull-Rom splines (stage 2) | uGUI mesh technique | not stated | - | 2019-02-14 | None (reading) |
| Z938 | SampleDelaunayTriangulation | (a) use | Delaunay triangulation demo in Unity (stage 2) | Reference for V49 G2 | not stated | - | 2018-10-11 | None (reading) |
| Z939 | SampleIL2CPP | (a) perf | 2017 IL2CPP samples: `TooMuchAllocating`, `SampleGCHandle`, `TooMuchReferences`, a build command (no README; stage 2) | Allocation, GC handles; likely outdated | not stated | - | 2017-04-12 | None (reading) |
| Z940 | UnityURP-ScreenSpaceFluid | (a) use | Custom URP pass drawing pseudo-fluid, book sample (stage 2) | URP render passes | not stated | MIT | 2021-12-02 | None (reading) |
| Z941 | unigeo | (a) use | Rust geometry (splines) called from Unity through native bindings, work in progress (stage 2) | Native plug-ins, near Z567 csbindgen | not stated | - | 2019-09-10 | None (reading) |

Skipped (grouped row Z885): Mrs.Driller (2016 game clone) and Triller (2017 dig game project, no README): game projects that name no technique, library or framework; non-Unity: 1234567, chef-repo, docker-compose-redis-cluster, docs (MDX, no description), dotfiles, elasticsearch-flavor, evelnote-for-evernote, fmushi, graph_path, hadashiA.github.io, helm-rubygems-local, Hepi, imagemagick-sylinderize, kunshika, LiquidShape, node-sass-brunch, node-wakati, onetime_token, pewpew, ppswf, psd2spine, rakugakijs, ray-tracing-iow, RippleLayer, sample-redis-cluster, sample-rx-mvvm, ScrollViewModoki, sexpression, sometuke, suzuri-actionscript-client, testkick, text2png, tyomecon, uturn, yasuri, yen (Ruby, JavaScript, CoffeeScript, Swift, Objective-C, Emacs Lisp, Java, Python, Rust, C++, ActionScript, shell; 2011-2019 except dotfiles).

Counts: 86 excluded, 12 kept (3 covered, 5 (a) perf, 4 (a) use), 38 skipped.

## mob-sakai

67 repositories. Excluded (8 forks, 38 archived): forks docker, MonoDetour, OpenSesameCompiler, openupm, prettypullrequests, UniText, unity-builder, unity-test-runner; archived ApiSystem, AssetSystem, AtlasImage, AtlasSystem, BlurringAtlasForUGUI, ButtonEx, CompositeToggle, CSharpCompilerSettingsForUnity, Demos, DissolveEffectForTMPro, DissolveEffectForUGUI, docker-unity, git-snapshot, GitDependencyResolverForUnity, InternalAccessibleCompiler, InternalAccessibleCompilerForUnity, JobcanExtensionForChrome, MainWindowTitleModifierForUnity, MeshEffectForTextMeshPro, MirrorReflectionEffectForUGUI, OpenSesameCompilerForUnity, ProjectBuilder, RotateMe, ScrollEx, ShinyEffectForTMPro, ShinyEffectForUGUI, StaticBluredScreen, SymbolCatalog, UIEffectSnapshot, UISystem, UITransition, UniIx, unity-activate, unity.package-manager.metadata, UnityAdventCalendar2021, UnityEventDrawerEx, UnityGitDependencyTest, VertexTextureFetchForUGUI.

All uGUI probe items below compare within uGUI only (uGUI against UI Toolkit stays neutral, Mark).

| Row | Repo | Class | Job | Knowledge topic or overlap group | Unity | Licence | Pushed | Proposed probe item |
|---|---|---|---|---|---|---|---|---|
| Z886 | ParticleEffectForUGUI | covered | Particles in uGUI without extra camera or RenderTexture | V48 U2 | see V48 | MIT | 2026-12-02 | Queued: V48 U2 |
| Z887 | UIEffect | covered | uGUI effects (shadow, outline, blur, ...) | V49 U3 | see V49 | MIT | 2026-12-11 | Queued: V49 U3 |
| Z888 | CompositeCanvasRenderer | (a) perf | Bakes several uGUI graphics into one RenderTexture and draws it (README: fewer draw calls; downsampling knob) | `ui/ui-gpu-cost.md`, draw calls | 2022.3 (v1.x for older) | MIT | 2026-07-04 | New: CompositeCanvasRenderer against the same elements drawn normally, static and animated: batches, Canvas rebuild ms, GPU ms, RenderTexture memory |
| Z889 | SoftMaskForUGUI | (a) perf | Soft (alpha) masking for uGUI; README: buffer updated only when needed, buffer size and anti-alias mode trade quality for cost | `ui/ui-gpu-cost.md` (RectMask2D, Mask) | 2019.4 (README), uGUI 2.0 and 6000.0+ supported | MIT | 2026-12-02 | New uGUI masking probe: SoftMask against `Mask` and `RectMask2D` (with softness): batches, rebuild cost, GPU ms, buffer memory |
| Z890 | UnmaskForUGUI | (a) perf | Reverse masking (holes) for uGUI | Same masking probe | 2017.1 | MIT | 2025-01-31 | Add to the masking probe |
| Z891 | UIMaterialPropertyInjector | (a) perf | Sets and animates material properties on uGUI graphics; README asks whether property changes allocate | `gc-allocation/unity-api-allocations.md` (MaterialPropertyBlock), UI | 2019.4 | MIT | 2026-07-02 | New: injector against per-element material instances: B per change, batches |
| Z892 | UIDynamicSampler | (a) perf | Reduces jaggies on scaled uGUI elements through a cached dynamic texture | UI GPU and memory | 2020.3 (badge 6000.0+) | MIT | 2026-06-12 | Optional: cost only (GPU ms, texture memory) against no component |
| Z893 | Coffee.Internal | (a) use | Package-development tools; includes NanoMonitor (README: zero-allocation stats monitor), OpenSesame package, SymbolicLinker, MinimalResource | Profiling overlay, build tooling | 2018.3/2019.4 | MIT | 2026-12-02 | None |
| Z894 | OpenSesame | (a) use | Custom Roslyn compiler that allows access to internals and privates of other assemblies | Compiler tooling | 2018.3 | NOASSERTION | 2021-11-19 | None |
| Z895 | SimpleBuildInterface | (a) use | Build CLI for all platforms without `-executeMethod` | Build tooling | 2018.1 | MIT | 2024-01-06 | None |
| Z896 | SubAssetEditor | (a) use | Editor for sub-assets (incl. removing missing-script sub-assets, 2023.2+) | Editor tooling | 5.5 (README), badge 6000.0+ | MIT | 2025-10-24 | None |
| Z897 | UpmGitExtension | (a) use | Package Manager UI for git packages | Editor tooling | 2020.1 | MIT | 2025-10-15 | None |
| Z898 | UnityBuiltinShaders | (a) use | Unity built-in shader source per Editor version (README lists 6000.1.6f1) | Shader reference | - | - | 2026-06-17 | None |
| Z899 | unity-changeset | (a) use | TypeScript tool that gets and lists Unity Editor changesets; same row: unity-changeset-action and unity-list-action (GitHub Actions for Unity CI) | CI tooling | - | MIT | 2026-12-17 | None |

Skipped (grouped row Z900): playground (scratch repo with one `RotateMe` script, the package of the archived RotateMe), github-unicoder and google-spreadsheet-favorite-bar (browser extensions, TypeScript/JavaScript), mob-sakai (profile), mob-sakai.github.io (site).

Counts: 46 excluded, 16 repos kept in 14 rows (2 covered, 5 (a) perf, 9 (a) use), 5 skipped.

## nuskey8

103 repositories. Excluded (28 forks, 2 archived): forks Arch, BitonicPixelSorter, Claudia, csbindgen, DotRush, draftly, gleam, gpui-component, hextra, luau, Mono.Debugger, mquickjs, NoJsonSchema, NuGetForUnity, ObservableCollections, OpenBLAS, openupm, pg-basic, play-games-plugin-for-unity, quiche, R3, rust_serialization_benchmark, typescript-sdk, unityroom-api, UnityScreenNavigator, VContainer, wgsl-spec, ZLinq; archived GemiNet, luau-dotnet.

Covered: Lua-CSharp (V47 L2, row Z901).

| Row | Repo | Class | Job | Knowledge topic or overlap group | Unity | Licence | Pushed | Proposed probe item |
|---|---|---|---|---|---|---|---|---|
| Z901 | Lua-CSharp | covered | Lua interpreter in C# | V47 L2 | see V47 | MIT | 2026-11-12 | Queued: V47 L2 |
| Z902 | NuLua | (a) perf | Native Lua 5.1-5.5, LuaJIT and Luau bindings; README: minimal C#-side heap allocations | V47 L2 (native route, beside xLua); `other-languages/lua.md` | netstandard2.1 | MIT | 2026-10-30 | Add to V47 L2 as a second native candidate |
| Z903 | Barrage | (a) perf | Entity Component System for .NET and Unity, with a source generator | V47 A2 (Arch against Entities) | netstandard2.1 | MIT | 2025-09-10 | Add to V47 A2 as a second managed ECS |
| Z904 | CsSqlite | (a) perf | SQLite bindings, Microsoft.Data.Sqlite-like API; README: Span/Unsafe, zero allocation; Unity package 1.2.0 | Master data, group 12 (`library-selection-more.md:10` names SQLite) | netstandard2.1 | MIT | 2026-10-01 | In the master-data probe with DryDB (Z882) |
| Z905 | Redb.NET | (a) perf | Bindings for redb (embedded key/value database in Rust); Unity packages 0.0.3 | Master data, group 12 | netstandard2.1 | MIT | 2026-07-24 | In the master-data probe (optional, native library per platform) |
| Z906 | Csv-CSharp | (a) perf | CSV/TSV serializer over UTF-8 bytes with a source generator | No knowledge topic (new job) | netstandard2.1 | MIT | 2026-05-09 | Question for Mark |
| Z907 | NRandom | (a) perf | RNG algorithms (README: xoshift, xoshiro, splitmix, PCG) as structs, plus weighted collections; Unity package 2.0.2 | V46 W1 (weighted picks); RNG: `jobs-burst-dots/burst-math.md` (`Unity.Mathematics.Random`) | netstandard2.1 | MIT | 2026-03-19 | Add its weighted collections to V46 W1; new RNG item: NRandom against `Unity.Mathematics.Random`, `System.Random`, `UnityEngine.Random`: ns per value, Mono and IL2CPP |
| Z908 | QuicHttpHandler | (a) perf | HTTP/3 for .NET Standard and Unity (version 0.1.0) | HTTP, group 12 (`UnityWebRequest`, `HttpClient` + YetAnotherHttpHandler) | 2021.3 | MIT | 2026-09-18 | Add to the optional HTTP item as the HTTP/3 option |
| Z909 | SpriteAfterimage | (a) perf | 2D afterimages drawn with `Graphics.RenderSpriteInstanced` (Unity 6.5+), no GameObject per afterimage | `rendering-engine/draw-call-method-choice.md` | 6000.5 (badge) | MIT | 2026-08-26 | New: `RenderSpriteInstanced` against pooled SpriteRenderers, 100 to 10k sprites: CPU ms, batches |
| Z910 | Zmij.NET | (a) perf | Port of Zmij double-to-string (Schubfach/xjb based), to `string` or `Span<byte>` | Text: group 4 (S1); `span-simd-concurrency/float-text.md`; J06-F35 (`Utf8Formatter` double allocates 64-72 B) | netstandard2.1 | MIT | 2026-05-24 | Add to S1 or a float-format item: Zmij against `double.TryFormat`, `Utf8Formatter`, ZString: ns and B, Mono and IL2CPP |
| Z911 | ValueResult | (a) perf | Zero-allocation `readonly struct` result type | Error handling without exceptions | netstandard2.1 | MIT | 2026-05-13 | None (source read) |
| Z912 | ReactiveInputSystem | (a) use | R3 extensions for the Input System | Input | 2021.3 | MIT | 2026-05-10 | None |
| Z913 | SemVer2 | (a) use | Semantic Versioning 2.0 parse and format (span-based) | Utility | netstandard2.1 | MIT | 2025-03-30 | None |
| Z914 | Expect | (a) use | Expression-based assertions (netstandard2.0; Unity use not stated) | Test tooling | netstandard2.0 | MIT | 2025-01-24 | None |
| Z915 | Gyazo.NET | (a) use | Gyazo API client for .NET and Unity; same row: Imgur.NET (Imgur API client, 2024-06-29) | Screenshot upload | netstandard2.1 | MIT | 2024-06-24 | None |
| Z916 | RomajiHelper | (a) use | Romaji parser for typing games, .NET and Unity | Gameplay utility | netstandard2.1 | MIT | 2026-05-09 | None |
| Z917 | FluentVisualElement | (a) use | Fluent extension methods for UI Toolkit | UI Toolkit | 6000.0 | MIT | 2026-02-13 | None |
| Z918 | UnityAgentClient | (a) use | Editor: connects AI agents (Gemini CLI, Claude Code, Codex CLI, ...) to the Editor; same row: acp-csharp (its Agent Client Protocol SDK, netstandard2.1) | Editor tooling | 2021.3 | MIT | 2025-11-05 | None |
| Z919 | UnityZedEditor | (a) use | Zed code-editor integration | Editor tooling | 2021.3 | MIT | 2026-08-15 | None |
| Z920 | URPInvert | (a) use | URP post-processing effect that inverts colours | Rendering sample-sized package | 6000.0 | MIT | 2026-02-08 | None |
| Z921 | DotnetAgentIde | (a) use | CLI for AI agents to navigate C# code (net10.0); whether it reads Unity-generated `.csproj` files is not stated | Agent tooling | not stated | MIT | 2026-12-22 | None |
| Z942 | UnityPhysicsCollisionEventsExample | (a) use | Unity Physics (DOTS) collision-event sample (stage 2) | DOTS physics usage | not stated | Unlicense | 2026-06-18 | None (reading) |
| Z943 | SmolStr | (a) perf, CoreCLR player only | Small-string optimized string type (net8.0/net10.0; stage 2) | Strings | CoreCLR player | NOASSERTION | 2026-03-13 | CoreCLR player only: SmolStr against `string` for short keys (create, compare, hash, `Dictionary` lookup, B) |
| Z944 | DotWasm | (a) perf, CoreCLR player only | Experimental pure C# WebAssembly runtime, Wasm 3.0 proposals incl. Wasm GC (net10.0+; stage 2) | Embedded scripting (V47 L2) | CoreCLR player | MIT | 2026-05-27 | Optional V47 L2 candidate on the CoreCLR player |
| Z945 | AsyncConsoleReader | (a) use, CoreCLR player only | Cancelable non-blocking console reads (net8.0+; stage 2): console commands in headless server builds | Headless server tooling | CoreCLR player | MIT | 2025-10-19 | None |
| Z946 | BlasSharp | (a) perf, CoreCLR player only | BLAS/LAPACK bindings: OpenBLAS, MKL, Apple Accelerate (net8.0/net9.0, native libraries per platform; Unity use not stated; stage 2) | Large dense linear algebra; no knowledge topic | CoreCLR player | MIT | 2025-07-19 | None |

Skipped (grouped row Z922): Tacos (incremental computation framework inspired by salsa, net10.0+; no game, Editor or Unity use stated), McpToolkit (MCP framework, net8.0+; it would run as an external process, Unity use not stated), gitignore-cli (generic `.gitignore` CLI, net8.0/net9.0; not among the six re-triaged); other languages with no Unity use: apple-translation-cli, ase2ttf, astroscrap, beatd, c.mbt, codemirror-lang-glsl, docs-rs-mcp, draw-tokyo-3, fastosc, gitaccount, github-devcard, go-cliapp, godot-docs-mcp, kill9-game, lazydsh, lisp.mbt, lkv, lualift, moon-bindgen, moonbit-brainfuck, myedit, NativeFileDialog.js, obsidian-zenn-theme, oneshot.mbt, osc-wasm, osc2ws, p5run, raylib.mbt, react-keyboard-visualizer, red-green-tree-example, rmquickjs, shader_minifier.mbt, simd-base64, tiptap-code-block-gpu-lexer, zerocbor, zerompk (Rust, TypeScript, JavaScript, MoonBit, Go, Swift, GLSL, CSS, WebAssembly); fonts and repo plumbing: ase2ttf-font, TinyBlack-Font, github-actions-sandbox, homebrew-tap, nuskey8 (profile), openblas-build-actions.

Counts: 30 excluded, 28 repos kept in 26 rows (1 covered, 13 (a) perf, 14 (a) use; 4 of them CoreCLR player only), 45 skipped.

## Earlier Cysharp skips under the new rule

Descriptions from the GitHub API, 2026-12-22. Stage 2 applied the coordinator's instruction (Mark's skip rule) to research/sources.md:

- Changed to `todo` (note "re-triaged 2026-12-22, Mark's skip rule"): Z496 CsprojModifier (Editor tool for generated `.csproj` files), Z571 RuntimeUnitTestToolkit (CLI/GUI front end of the Unity Test Runner on any platform).
- New `todo` rows, from J15.md "Cysharp triage, not listed": Z947 SlnMerge (merges solution files when Unity generates them; NOASSERTION), Z948 DFrame ("Distributed load testing framework for .NET and Unity"), Z949 RandomFixtureKit (random and edge-case values for unit tests, ".NET Standard and Unity"), Z950 GrpcWebSocketBridge (gRPC over WebSocket; README: Unity 6.3 or later, Unity WebGL client sample).
- New `todo` rows with the note "keep if it loads in a Unity headless player (probe V51 HL1)": Z951 MagicOnion server side (client side done in Z563), Z952 LogicLooper (server loop-action library; README names Unity only as an analogy), Z953 Multicaster (invokes multiple instances or clients).
- Skipped by the "useful from Unity" test (no rows, as in J15.md):
  - ConsoleAppFramework: it builds standalone .NET console applications (`ConsoleAppFramework.Abstractions` targets net8.0 and net10.0), and its README does not mention Unity. Unity Editor and build scripts run inside the Editor (menu items or `-executeMethod`), not as console applications, so there is no use from Unity code. An external build tool written with it would not be Unity-specific.
  - ProcessX: it targets net11.0 only (`src/ProcessX/ProcessX.csproj`), so it cannot load in the Unity Editor (Mono), in Mono or IL2CPP players, or in the .NET 10 CoreCLR player. Editor or build scripts therefore cannot call it.
- New `todo` row: Z954 MagicOnion.Template.Unity (template of the MagicOnion "Quick Start with Unity and .NET Server", based on Unity 6000.0.36f1's Universal 3D template; an example of the client/server setup).
- Still skipped: Kokuban (terminal string styling), AIApiTracer (reverse proxy for AI API calls), Preferis (browser switcher), RingController (phone ring settings), DocfxTemplate (docs template), Actions (no description), HttpClientTestServer (test server for YetAnotherHttpHandler). Z483, Z487 and Z628 stay skipped as covered by other findings.

## Mark's answers (2026-12-22, HANDOFF.md Decisions "CT1 questions") and open questions

Answered, reflected in the rows:

- Latios: "Probe all that you think are worthy/could be usefull to us". Coordinator's pick: QVVS Transforms, Myri, Calligraphics and AclUnity join V49 L3 beside Psyshock and Kinemation; Core's RNG joins the new RNG item; Calci, LifeFX and Unika get source reads only (Z862, Z865).
- The four jobs with no knowledge topic all get probe items in batch V51: Csv-CSharp (Z906), Yggdrasil (Z871), EntitiesEvents (Z845), BlobHashMaps (Z861).
- ChibiRuby joins V47's scripting probe; embedded scripting is one job (Z881).
- The .NET 8+-only libraries are re-triaged for the CoreCLR player: SmolStr, DotWasm, AsyncConsoleReader and BlasSharp kept as CoreCLR player only (Z943-Z946); Tacos and McpToolkit stay skipped (Z922).
- Demos, examples, samples and repositories without a licence file are re-triaged (stage 2 rows above).

Open:

1. Physics: should UnityPhysics2DPlugin (Z849; 0.1.0, last push 2023-10) be a candidate in Ph1 or Ph2?
2. Master data: should the proposed DryDB, MasterMemory, `Dictionary`, CsSqlite (and Redb.NET) probe go into a batch?
3. Should DotWasm (Z944) join V47 L2 as a CoreCLR-player-only candidate?
