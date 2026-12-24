# Localize lighting and shadow bottlenecks

Unity 6.7 / URP 17.7. Follow [device measurement](../measurement/capture-procedure.md); open only the matching topic below. Editor timings are not Player acceptance; clocks, build backend, debug features and shader inclusion matter.

| Symptom | Inspect and falsify | Next action |
| --- | --- | --- |
| Shadows dominate GPU | MainLightShadow/AdditionalLightsShadow geometry versus opaque receiver shading; caster draws/triangles, alpha tests, actual atlas | [Casters](shadow-casters.md) if producer-bound; [PCF](shadow-filtering-pcf.md) if receiver-bound |
| Resolution drops/flicker | Requested/allocated atlas slots, slice count, omitted lights, warnings and priority changes | [Atlas](shadow-atlas.md); separate bias/cascade instability |
| CPU culling/setup high | Camera count, CullScriptable/shadow culling, Forward+ Setup/Complete/Upload and job timeline | [Assignment](light-assignment.md); reduce candidates/overlap, check waits |
| Forward+ slower | Fixed setup/upload versus short lists; compare same visible lighting and transparent coverage | [Path selection](rendering-path-selection.md); don't count Forward-dropped lights as savings |
| Deferred bandwidth high | G-buffer formats/MRTs, layers, depth prepass and load/store/render-pass merging | [Hardware](lighting-hardware.md); preserve material/AA requirements |
| Reflection spikes | Six face capture, filtering, simultaneous dirty probes and render completion | [Reflection scheduling](reflection-performance.md) |
| GI/APV memory or spikes | Actual cells/pools/scenarios, streaming I/O/upload, topology updates and state changes | [Probes](probe-performance.md), existing Surface Cache evidence |
| Lightmap memory/hitches | Imported format, atlas/mip residency and overlap during scene/set changes | [Lightmap memory](lightmap-memory.md) |
| Mobile throttling | Sustained clocks/temperature/power and external memory work | [Hardware](lighting-hardware.md); cold FPS is insufficient |
| Excessive 2D batches | Light Batching Debugger set differences; 2D texture/draw/pass counters | [2D cost](lighting-2d-cost.md) |

Use Rendering Debugger Lighting Complexity/cascade views to explain coverage, Frame Debugger for pass ownership, and GPU captures for actual formats/draws/timing. Some debug/Render Graph markers require the appropriate Debug/Checked managed variant; don't compare its timings against an optimized build without labeling the difference. Generic whole-frame draw counters do not isolate shadow draws.

Change one producer/receiver/settings dimension at a time; retain camera/content/resolution and an image reference. Warm variants, repeat in opposite orders, keep raw CPU/GPU samples, report medians/tails and instability. Capture transitions separately from steady state. A source-derived sample count or memory equation is not a measured millisecond/byte allocation.

Sources: [Unity debugger](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/understand-performance/rendering-debugger/use), [native evidence/procedures](../../research/lighting-shadow-performance/benchmarks.md).
