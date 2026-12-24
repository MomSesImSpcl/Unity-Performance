# Original finite fixtures

Unity 6000.7.1f1 / URP-Core 17.7.0. Use a new disposable project; never copy these Editor scripts into a production project or run them against user assets. They create/replace probe assets/settings/scenes and a local Build/Evidence folder. No third-party shader code is included.

1. `node prepare-project.cjs C:/path/to/new-empty-project` creates the scaffold using packages bundled with the matching Editor. If the Editor is elsewhere, change only that explicit installation path in the scaffold script.
2. Launch that Editor with `-batchmode -force-d3d12 -projectPath ... -executeMethod LightingProbeBootstrap.Prepare -logFile ...`. Check `LIGHTING_PREPARED` and Evidence/prepare.txt before the next increment.
3. Copy LightingBench.cs and LightingScalar.compute to Assets/Probe, LightingNativeChecks.cs to Assets/Editor; the scaffold already copies LightingProbeBootstrap.cs. No package install is required beyond the bundled dependencies.
4. Run `LightingProbeBootstrap.Build` in the same way. It references all four pipelines in quality levels, uses linear/MSAA 1/frame-timing stats and builds a Windows CoreCLR Development player. Check build.txt and the build log, not just process start.
5. Run the player at 1280×720, D3D12, windowed, VSync off, with its working directory containing its own Evidence folder. The player runs 37 cases × 2 reversed-order repeats, discards 120 frames, accepts 240 unique positive timing records, writes raw distributions and summaries, then exits. It rejects missing GPU samples with a finite timeout. Hidden execution here produced zero GPU/render time and no captures: no performance results are accepted. Use an actively rendering supported device/window for a future measurement, with no competing Unity/build/timed work.
6. Separately run `LightingNativeChecks.Run` in batch mode. It uses explicit StandardRequest off-screen camera renders and synchronous pixel readback, followed by eight scalar GPU checks. Those checks passed here; their times are deliberately not measured.

The benchmark fixture allocates scene objects/buffers once; per-frame timing reads are O(1), with boundary report allocation/sorting outside measured windows. It releases recorders on destroy. Screenshots hold the case for five frames before the next state; sampling then warms again. It supplies no production pooling/cache/filter manager.

[Evidence contract and limitations](../benchmarks.md), [manifest](../evidence/manifest.json). `node check-evidence.cjs` verifies the published inventory, coverage links, checksums and arithmetic examples without launching Unity. Full repository validation remains `node scripts/validate-skills.cjs` from the plugin root.
