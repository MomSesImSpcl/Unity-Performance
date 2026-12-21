## Native profilers: tools, counters, symbols

Native CPU profilers on a Unity player (tool matrix: [profiling tools](profiling-tools.md)): which free tools exist, which give hardware counters, and how each backend's frames get names.

### More tools

- **Linux perf** and **Android simpleperf**: free counter tools for any CPU vendor. simpleperf ships in the NDK r27c bundled with the Editor's Android module; the app must be `debuggable` or (Android 10 and later) `profileable`.
- **Windows**: WPR/WPA (free, admin to record), PerfView (free; its .NET GC and JIT views stay empty for Unity) and ultra (free, Firefox Profiler output; not tried with Unity).
- **Tracy** (free): its client must be compiled into the player; Unity markers reach it only through a native plug-in (Development players).

### Hardware counters

- Pick the tool by OS and CPU vendor: Windows on Intel, VTune; Windows on AMD, uProf; Linux, perf (any vendor), VTune (Intel) or uProf (AMD); Android, simpleperf. Tracy gives counters only on Linux and Android; the Unity Profiler gives none.
- State the CPU model, tool and version with every counter result: counter names and results do not transfer between vendors or to ARM mobile cores.

### Symbols

- **IL2CPP**: `GameAssembly.pdb` is not in the player folder but in `<Product>_BackUpThisFolder_ButDontShipItWithYourGame`. Add that folder and the Editor's engine PDBs (Windows: `PlaybackEngines/windowsstandalonesupport/Variations/<variant>`) to the symbol path, and keep the folder with each capture: the DLL names a `Library` path that the next build overwrites.
- **C# lines on IL2CPP**: the PDB maps to the generated C++. Add `--emit-source-mapping` to the additional IL2CPP arguments to get `//<source_info:file:line>` comments in it; the Editor adds it on its own only when Cloud Diagnostics can upload crash reports. The flag leaves the machine code unchanged (Windows x64 Release), but the build is not bit-identical (some metadata is reordered), so compare code, not file hashes. Its comments and `Symbols/LineNumberMappings.json` hold local source paths and stay in the BackUpThisFolder (not shipped): keep that folder of the flagged build with the capture.
- **Burst**: release builds export only hashed names (the `lib_burst_generated` manifest maps them back). Force Debug Information or a Development build adds a PDB with readable names; Force Debug Information keeps the optimized code apart from one stub call per entry point.

### Mono JIT frames

- Players cannot write a perf map or jitdump, so Linux and Android tools never name Mono JIT frames.
- Windows: every Mono player publishes JIT method names through ETW (`UNITY_DISABLE_ETW_PROFILING=1` turns it off), so ETW tools name them (Superluminal, WPA, PerfView; ultra expected, not run). VTune names them in a Development Mono player started with `-profiler-enable-vtune-markers`. Windows Development players also send Unity markers to VTune, PIX and Superluminal without a plug-in.
