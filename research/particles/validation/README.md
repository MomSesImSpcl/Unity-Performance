# Reproduce the scoped particle probes

Original test sources for Unity **6000.7.1f1**, Windows x64. These are research fixtures, not a game framework. [Results and limits](../followup-validation.md). A working Unity license and the Windows Build Support module are required; the scripts do not activate or alter licensing.

Use a short, disposable scratch root. Long project/cache paths caused missing shader-template imports in the first SRP attempt even though Unity exited zero. Keep the repository outside the scratch project's Assets folder. Never point preparation at an existing game: the generator owns and overwrites its probe files/settings.

1. Prepare one project from this folder:

   ```text
   node prepare-project.cjs Builtin C:/UnityProbe "C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor"
   ```

   Replace `Builtin` with `URP`, `HDRP` or `URP2D` as needed. Versions are read from that Editor's bundled package manifests, not unpinned registry latest versions. Source uses C# 9 and public Unity APIs. Run projects separately.

2. URP2D additionally needs a local clone of [UI Particle](https://github.com/mob-sakai/ParticleEffectForUGUI) at `d3d52f0ba9eff5e170cbea967154709965d1d61e` (4.15.1, MIT). Pass its absolute directory as the fifth argument, or place it at `<scratchRoot>/ui-particle`. It is only a disposable integration dependency; no adapter source/assets are included here.

3. Run the installed Unity executable under the licensed account with `-batchmode -quit -projectPath <scratchRoot>/<kind> -executeMethod ValidationBootstrap.Prepare -logFile <log>`. Check the log for compilation/import/shader errors, not only exit code. This creates public pipeline assets and sets Built-in Gamma / SRP Linear to reproduce the recorded scope. Run Prepare once per fresh project.

4. With the same arguments, run `ValidationRender.Run` for two 25-family contact sheets, shader checks, creation Undo and prefab rerun. `Evidence/recipes.json` is capture metadata, not visual acceptance. Manually inspect the PNGs.

5. For Built-in, run `ValidationBuild.Build`. The Player is `Build/ParticleValidation.exe`. Add `-probeRelease` to the Editor build command for `ReleaseBuild/ParticleValidation.exe`. This is a local Mono comparison, not an IL2CPP shipping build. Start each Player from a separate empty working directory with `-batchmode -screen-width 960 -screen-height 640 -screen-fullscreen 0 -logFile <log>`. `-lifecycleOnly` executes the short functional gate. Full runs write `PlayerEvidence/` and exit after 36 windows. Keep other Editor/shader jobs quiet while timing.

6. For URP2D, run `ValidationIntegrationBuild.Build`, then `IntegrationBuild/Integration.exe` from that project's directory with the same graphical batch Player arguments. This copies the installed official Simple_Loop template into scratch through AssetDatabase; neither the graph nor its dependencies are redistributed here. Inspect `IntegrationEvidence/` and the exit code.

On Windows, launch unattended processes with `Start-Process -WindowStyle Hidden -PassThru` and wait on the returned process's `.WaitForExit()`. The explicit camera render is necessary because hidden windows skipped automatic rendering in this environment. It narrows acceptance of screen-space UI and automatic camera culling. Never pass `-nographics` to these graphical probes.

The [committed evidence](evidence/) contains selected images and finite results, not Players, Library caches, imported samples, licensed art or full machine logs. Run `node check-evidence.cjs` here to check that the recorded sets are complete and internally consistent. It does not rerun Unity or grade artistic quality.
